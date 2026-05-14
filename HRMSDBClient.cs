using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using NLog;
using System.Text.RegularExpressions;

namespace DBPAPI.Business
{
    public class HRMSDBClient
    {
        private readonly string _oracleConnStr = ConfigurationManager.ConnectionStrings["HRMSDB"].ConnectionString;
        private readonly string _sqlConnStr = ConfigurationManager.ConnectionStrings["HRMSAppDB"].ConnectionString;
        private readonly string _sqlConnStrKC = ConfigurationManager.ConnectionStrings["KCDB"].ConnectionString;
        Logger _logger = LogManager.GetCurrentClassLogger();
        public string GetEmployeeAttendanceHistory(string employeeId)
        {
            try
            {
                _logger.Info("GetEmployeeAttendanceHistory START | EmployeeId=" + employeeId);

                if (string.IsNullOrWhiteSpace(employeeId))
                    throw new Exception("EMPLOYEE_ID is required.");

                const string sql = @"
        SELECT EMPLID,
               DEPTID,
               DATE1,
               PUNCH_TIME_1,
               PNB_PUNCH_IN_TYPE,
               PUNCH_TIME_2,
               PNB_PUNCH_OUT_TYPE
        FROM SYSADM.PS_PNB_BIO_ATND_VW
        WHERE EMPLID = :EMPLID
          AND DATE1 >= ADD_MONTHS(TRUNC(SYSDATE, 'MM'), -2)
          AND DATE1 < ADD_MONTHS(TRUNC(SYSDATE, 'MM'), 1)
        ORDER BY DATE1 DESC";

                using (var conn = new OracleConnection(_oracleConnStr))
                using (var cmd = new OracleCommand(sql, conn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Add(":EMPLID", OracleDbType.Varchar2).Value = employeeId;

                    _logger.Info("Opening Oracle connection");

                    conn.Open();

                    _logger.Info("Oracle connection opened successfully");

                    using (var reader = cmd.ExecuteReader())
                    {
                        var table = new DataTable();

                        table.Load(reader);

                        _logger.Info("Attendance rows fetched = " + table.Rows.Count);

                        return JsonConvert.SerializeObject(table);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("GetEmployeeAttendanceHistory FAILED | EmployeeId=" +
                              employeeId + " | Error=" + ex.Message);

                _logger.Error("STACKTRACE | " + ex.StackTrace);

                throw;
            }
            finally
            {
                _logger.Info("GetEmployeeAttendanceHistory END | EmployeeId=" + employeeId);
            }
        }

        // Q1 – XLAT
        public string GetXlatEffLov(string fieldName = null, string fieldValue = null, string xlatLongName = null)
        {
            const string sql = @"
        SELECT
            FIELDNAME,
            FIELDVALUE,
            XLATLONGNAME
        FROM PS_PNB_XLAT_EFF_VW WITH (NOLOCK)
        WHERE
            (@FIELDNAME IS NULL OR FIELDNAME = @FIELDNAME)
        AND (@FIELDVALUE IS NULL OR FIELDVALUE = @FIELDVALUE)
        AND (@XLATLONGNAME IS NULL OR XLATLONGNAME = @XLATLONGNAME)";

            SqlParameter[] parameters =
            {
        new SqlParameter("@FIELDNAME", (object)fieldName ?? DBNull.Value),
        new SqlParameter("@FIELDVALUE", (object)fieldValue ?? DBNull.Value),
        new SqlParameter("@XLATLONGNAME", (object)xlatLongName ?? DBNull.Value)
    };

            return ExecuteLovQuery(sql, parameters);
        }

        // Q2 – MOB LOV T1
        public string GetMobLovT1()
        {
            const string sql = @"SELECT * FROM PS_PNB_MOB_LOV_T1 WITH (NOLOCK)";
            return ExecuteLovQuery(sql);
        }

        // Q3 – MOB LOV T2
        public string GetMobLovT2()
        {
            const string sql = @"SELECT * FROM PS_PNB_MOB_LOV_T2 WITH (NOLOCK)";
            return ExecuteLovQuery(sql);
        }

        // Q4 – COUNTRY
        public string GetCountryLov()
        {
            const string sql = @"SELECT * FROM PS_COUNTRY_TBL WITH (NOLOCK)";
            return ExecuteLovQuery(sql);
        }

        // Q5 – STATE
        public string GetStateLov()
        {
            const string sql = @"SELECT * FROM PS_STATE_VW WITH (NOLOCK)";
            return ExecuteLovQuery(sql);
        }

        // 🔁 Common executor
        private string ExecuteLovQuery(string sql)
        {
            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);
                    return JsonConvert.SerializeObject(table);
                }
            }
        }

        private string ExecuteLovQuery(string sql, SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = CommandType.Text;

                // Add parameters if provided
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);
                    return JsonConvert.SerializeObject(table);
                }
            }
        }

        public string UploadBlueCircular(
    string fileName,
    string base64FileContent,
    string uploadedBy)
        {
            using (var conn = new SqlConnection(
                ConfigurationManager.ConnectionStrings["HRMSAppDB"].ConnectionString))
            {
                conn.Open();

                // Convert Base64 to bytes
                byte[] fileBytes = Convert.FromBase64String(base64FileContent);

                decimal fileSizeMB = Math.Round(
                    (decimal)fileBytes.Length / (1024 * 1024), 2);

                int insertedId = 0;

                string insertQuery = @"
        INSERT INTO BlueCirculars 
        (FileName, FileContent, FileSizeMB, UploadedBy)
        OUTPUT INSERTED.Id
        VALUES (@FileName, @FileContent, @FileSizeMB, @UploadedBy)";

                using (var cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@FileName", fileName);
                    cmd.Parameters.AddWithValue("@FileContent", fileBytes);
                    cmd.Parameters.AddWithValue("@FileSizeMB", fileSizeMB);
                    cmd.Parameters.AddWithValue("@UploadedBy", uploadedBy);

                    insertedId = (int)cmd.ExecuteScalar();
                }

                // Fetch inserted record
                string selectQuery = @"
        SELECT FileName, FileContent, FileSizeMB, 
               UploadedBy, CreatedDate 
        FROM BlueCirculars 
        WHERE Id = @Id";

                using (var selectCmd = new SqlCommand(selectQuery, conn))
                {
                    selectCmd.Parameters.AddWithValue("@Id", insertedId);

                    using (var reader = selectCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string name = reader.GetString(0);
                            // byte[] content = (byte[])reader["FileContent"];
                            decimal sizeMB = reader.GetDecimal(2);
                            string user = reader["UploadedBy"].ToString();
                            DateTime createdDate =
                                (DateTime)reader["CreatedDate"];

                            //string base64File =                                Convert.ToBase64String(content);

                            var response = new
                            {
                                ResponseStatus = "Success",
                                Message = "Circular stored successfully.",
                                FileName = name,
                                FileSizeMB = sizeMB,
                                UploadedBy = user,
                                CreatedDate = createdDate
                                    .ToString("yyyy-MM-dd HH:mm:ss"),
                                //Base64FileContent = base64File
                            };

                            return JsonConvert.SerializeObject(response);
                        }
                        else
                        {
                            throw new Exception(
                                "Inserted circular not found.");
                        }
                    }
                }
            }
        }

        public string GetQualificationList()
        {
            const string sql = @"
        SELECT JPM_CAT_ITEM_ID,
               DESCR100
        FROM PS_PNB_QUAL_DRV WITH (NOLOCK)
        ORDER BY JPM_CAT_ITEM_ID";

            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);
                    return JsonConvert.SerializeObject(table);
                }
            }
        }


        public string GetBoardUniversityList()
        {
            const string sql = @"
        SELECT JPM_CAT_ITEM_ID,
               DESCR100
        FROM PS_PNB_JPM_BOARD_V WITH (NOLOCK)
        ORDER BY JPM_CAT_ITEM_ID";

            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);
                    return JsonConvert.SerializeObject(table);
                }
            }
        }
        public string GetCreditCardVariantList()
        {
            const string sql = @"
    SELECT 
        CARD_VARIANT,
        VALUELIST,
        DESCR100
    FROM PS_PNB_CRED_SET_TB A WITH (NOLOCK) 
    WHERE A.EFF_STATUS = 'A'
      AND A.EFFDT =
      (
          SELECT MAX(AA.EFFDT)
          FROM PS_PNB_CRED_SET_TB AA WITH (NOLOCK)
          WHERE AA.VALUELIST = A.VALUELIST
            AND AA.CARD_VARIANT = A.CARD_VARIANT
      )
    ORDER BY DESCR100";

            using (SqlConnection conn = new SqlConnection(_sqlConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }
        public string GetAddressTypeList()
        {
            const string sql = @"
    SELECT 
        ADDRESS_TYPE,
        ORDER_BY_SEQ,
        ADDR_TYPE_DESCR,
        ADDR_TYPE_SHORT,
        DATA_TYPE_CD
    FROM PS_ADDRESS_TYP_TBL WITH (NOLOCK)
    ORDER BY ORDER_BY_SEQ";

            using (SqlConnection conn = new SqlConnection(_sqlConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }

        public string ValidateAdminDevice(string employeeId, string serverUUID)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
                throw new Exception("EMPLOYEE_ID is required.");

            if (string.IsNullOrWhiteSpace(serverUUID))
                throw new Exception("ServerUUID is required.");

            const string sql = @"
        SELECT TOP 1 EmployeeId, ServerUUID, AllowSOLUpdate, isAdmin
        FROM HRMS_Device_Registration WITH (NOLOCK)
        WHERE isActive = 1
          AND IsVerified = 1
          AND isAdmin = 1
          AND EmployeeId = @EmployeeId
          AND ServerUUID = @ServerUUID";

            using (SqlConnection conn = new SqlConnection(_sqlConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@EmployeeId", SqlDbType.VarChar)
                    .Value = employeeId;

                cmd.Parameters.Add("@ServerUUID", SqlDbType.VarChar)
                    .Value = serverUUID;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }
        public string GetCyberIncidentTypeList()
        {
            const string sql = @"
    SELECT PNB_CY_INCIDENT_TY
    FROM PS_PNB_INTI_T WITH (NOLOCK)
    ORDER BY PNB_CY_INCIDENT_TY";

            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }

        public string GetCyberIncidentSubTypeList(string incidentType)
        {
            if (string.IsNullOrWhiteSpace(incidentType))
                throw new Exception("PNB_CY_INCIDENT_TY is required.");

            const string sql = @"
    SELECT PNB_CY_INCIDENT_TY,
           PNB_SU_INCIDENT_TY
    FROM PS_PNB_INTI_SUB_T WITH (NOLOCK)
    WHERE PNB_CY_INCIDENT_TY = @PNB_CY_INCIDENT_TY
    ORDER BY PNB_SU_INCIDENT_TY";

            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@PNB_CY_INCIDENT_TY", incidentType);

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }

        public string GetCircularMetadataDateWise(string fromDate, string toDate)
        {
            if (string.IsNullOrWhiteSpace(fromDate) || string.IsNullOrWhiteSpace(toDate))
                throw new Exception("FromDate and ToDate are required.");

            const string sql = @"
                            SELECT
                                t1.ID,
                                t1.Name,
                                t1.Title,
                                t2.MenuText AS DivisionName,
                                t1.Description,
                                CONVERT(VARCHAR(10), t1.Effective_Date, 103) AS EffectiveDate,
                                t1.Circular_No,
                                CONVERT(VARCHAR(19), t1.Upload_Date, 120) AS UploadDate,
                                t1.Type,
                                t1.Status,
                                ISNULL(t1.Circular_Status,'') AS CircularStatus,
                                ISNULL(t1.Mastercir_ID,0) AS MasterCircularId
                            FROM TBLFilesData t1
                            LEFT JOIN tblMenu t2
                                ON t1.Division = t2.ID
                            WHERE t1.UPDDate BETWEEN @FromDate AND @ToDate
                              AND t1.Status = 1
                              AND t1.Type NOT IN (
                                    'Link File',
                                    'All faculties with Contacts',
                                    'PNB History',
                                    'Bank Business Data',
                                    'Peer Bank Deposit Rate Comparision',
                                    'Result Page Link',
                                    'Training Data',
                                    'Md Message',
                                    'FAQ'
                              )
                            ORDER BY t1.UPDDate DESC";

            using (var conn = new SqlConnection(_sqlConnStrKC))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }

        public string GetCircularMetadataDateWiseOld(string fromDate, string toDate)
        {
            if (string.IsNullOrWhiteSpace(fromDate) || string.IsNullOrWhiteSpace(toDate))
                throw new Exception("FromDate and ToDate are required.");

            const string sql = @"
    SELECT
        ID,
        Title,
        Circular_No,
        Effective_Date,
        Type,
        Description,
        Status
    FROM TBLFilesData
    WHERE Effective_Date BETWEEN @FromDate AND @ToDate
      AND Status = 1
    ORDER BY Effective_Date DESC";

            using (var conn = new SqlConnection(_sqlConnStrKC))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }

        public string GetCircularContentOld(string circularId)
        {
            if (string.IsNullOrWhiteSpace(circularId))
                throw new Exception("CircularId is required.");

            const string sql = @"
    SELECT
        TFD.ID,
        TFD.Title,
        TFD.Name,
        CFT.File_type,
        CFT.file_stream
    FROM TBLFilesData TFD
    INNER JOIN KCWFileStore CFT
        ON TFD.Name + '.' + CFT.File_type = CFT.Name
    WHERE TFD.ID = @Id";

            using (var conn = new SqlConnection(_sqlConnStrKC))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Id", circularId);

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }
        /* public string GetCircularContent(string circularId)
         {
             if (string.IsNullOrWhiteSpace(circularId))
                 throw new Exception("CircularId is required.");

             const string sql = @"
     SELECT
         TFD.ID,
         TFD.Title,
         TFD.Name,
         CFT.File_type,
         CFT.file_stream
     FROM TBLFilesData TFD
     INNER JOIN KCWFileStore CFT
         ON TFD.Name + '.' + CFT.File_type = CFT.Name
     WHERE TFD.ID = @Id";

             using (var conn = new SqlConnection(_sqlConnStrKC))
             using (var cmd = new SqlCommand(sql, conn))
             {
                 cmd.Parameters.AddWithValue("@Id", circularId);

                 conn.Open();

                 using (var reader = cmd.ExecuteReader())
                 {
                     if (!reader.Read())
                         throw new Exception("Circular not found.");

                     byte[] fileBytes = (byte[])reader["file_stream"];

                     var result = new
                     {
                         ID = reader["ID"].ToString(),
                         Title = reader["Title"].ToString(),
                         Name = reader["Name"].ToString(),
                         FileType = reader["File_type"].ToString(),
                         FileBase64 = Convert.ToBase64String(fileBytes)
                     };

                     return JsonConvert.SerializeObject(result);
                 }
             }
         }*/
        public string GetCircularContent(string circularId, string employeeId)
        {
            if (string.IsNullOrWhiteSpace(circularId))
                throw new Exception("CircularId is required.");

            const string sql = @"
SELECT
    TFD.ID,
    TFD.Title,
    TFD.Name,
    CFT.File_type,
    CFT.file_stream
FROM TBLFilesData TFD
INNER JOIN KCWFileStore CFT
    ON TFD.Name + '.' + CFT.File_type = CFT.Name
WHERE TFD.ID = @Id";

            using (var conn = new SqlConnection(_sqlConnStrKC))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Id", circularId);

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new Exception("Circular not found.");

                    byte[] fileBytes = (byte[])reader["file_stream"];
                    string fileType = reader["File_type"].ToString();

                    // ✅ Apply watermark only for PDF
                    if (fileType.Equals("pdf", StringComparison.OrdinalIgnoreCase))
                    {
                        fileBytes = PDFOperations.AddPdfWatermark(fileBytes, employeeId);
                    }

                    var result = new
                    {
                        ID = reader["ID"].ToString(),
                        Title = reader["Title"].ToString(),
                        Name = reader["Name"].ToString(),
                        FileType = fileType,
                        FileBase64 = Convert.ToBase64String(fileBytes)
                    };

                    return JsonConvert.SerializeObject(result);
                }
            }
        }

        public string GetLocationHoliday(string location, string holidayMonthYear)
        {
            if (string.IsNullOrWhiteSpace(location))
                throw new Exception("LOCATION is required.");

            if (string.IsNullOrWhiteSpace(holidayMonthYear))
                throw new Exception("HOLIDAY_MONTH_YEAR is required.");

            const string sql = @"
SELECT LOCATION,
       LOCATION_DESCR,
       CIRCLE_DESCR,
       ZONE_DESCR,
       HOLIDAY,
       DESCR,
       HOLIDAY_MONTH_YEAR
FROM PS_PNB_LOC_HOLIDAY WITH (NOLOCK)
WHERE LOCATION = @LOCATION
  AND HOLIDAY_MONTH_YEAR = @HOLIDAY_MONTH_YEAR
ORDER BY HOLIDAY";

            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@LOCATION", location);
                cmd.Parameters.AddWithValue("@HOLIDAY_MONTH_YEAR", holidayMonthYear);

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var result = new List<object>();

                    while (reader.Read())
                    {
                        result.Add(new
                        {
                            LOCATION = reader["LOCATION"].ToString(),
                            LOCATION_DESCR = reader["LOCATION_DESCR"].ToString(),
                            CIRCLE_DESCR = reader["CIRCLE_DESCR"].ToString(),
                            ZONE_DESCR = reader["ZONE_DESCR"].ToString(),
                            HOLIDAY = Convert.ToDateTime(reader["HOLIDAY"]).ToString("yyyy-MM-dd"),
                            DESCR = reader["DESCR"].ToString(),
                            HOLIDAY_MONTH_YEAR = reader["HOLIDAY_MONTH_YEAR"].ToString()
                        });
                    }

                    return JsonConvert.SerializeObject(result);
                }
            }
        }
        public string GetBranchLocationDetails()
        {
            const string sql = @"
    SELECT
        SOL_ID,
        SOL_NAME,
        SOL_TYPE,
        SOL_SUB_TYPE,
        LATITUDE,
        LONGITUDE,
        REC_STATUS,
        UPDATED_BY_EMPLOYEE_ID,
        UPDATED_BY_EMPLOYEE_ON
    FROM COMN_SOL_MASTER WITH (NOLOCK)
    WHERE REC_STATUS = 'ACTIVE'
    ORDER BY SOL_NAME";

            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }

        public string DeleteDeviceRegistration(string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
                throw new Exception("EMPLOYEE_ID is required.");

            // ✅ Regex validation for exactly 7 digits
            if (!Regex.IsMatch(employeeId, @"^\d{7}$"))
                throw new Exception("EMPLOYEE_ID must be exactly 7 digits.");

            const string sql = @"
        DELETE FROM HRMS_Device_Registration
        WHERE EmployeeId = @EmployeeId";

            using (SqlConnection conn = new SqlConnection(_sqlConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@EmployeeId", SqlDbType.VarChar).Value = employeeId;

                conn.Open();

                int rowsAffected = cmd.ExecuteNonQuery();

                return JsonConvert.SerializeObject(new
                {
                    Status = rowsAffected > 0 ? "Success" : "No Record Found",
                    RowsAffected = rowsAffected,
                    EmployeeId = employeeId
                });
            }
        }

        public string GetBlueCircularList()
        {
            const string sql = @"
        SELECT 
            Id,
            FileName,
            FileSizeMB,
            UploadedBy,
            CreatedDate
        FROM BlueCirculars WITH (NOLOCK)
        ORDER BY Id DESC";

            using (SqlConnection conn = new SqlConnection(_sqlConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }

        public string GetAppVersion(string platform)
        {
            if (string.IsNullOrWhiteSpace(platform))
                throw new Exception("Platform is required.");

            const string sql = @"
    SELECT TOP 1
           Platform,
           LatestVersion,
           MinimumVersion,
           MinimumBuildNumber,
           ForceUpdate,
           StoreUrl
    FROM HRMS_APP_VERSION_MASTER
    WHERE Platform = @Platform
      AND IsActive = 1";

            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Platform", platform.ToUpper());

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }


        public string GetDeviceRegistrationList(string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
                throw new Exception("EMPLOYEE_ID is required.");

            const string sql = @"
    SELECT RegistrationId,
           EmployeeId,
           DeviceUUID,
           ServerUUID,
           EmployeeType,
           OTPExpiry,
           IsVerified,
           RegistrationDate,
           CreatedIP,
           isActive,
           Phone,
           Email,
           ReceivedIP,
           VerifiedDate,
           ResendCount,
           LastResendTime,
           OtpPurpose,
           isAdmin,
           DeviceUUID_Original,
           IsOTPSent,
           SentTime
    FROM dbo.HRMS_Device_Registration WITH (NOLOCK)
    WHERE EmployeeId = @EmployeeId
    ORDER BY RegistrationId DESC";

            using (SqlConnection conn = new SqlConnection(_sqlConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }

        public string ValidateRegisteredDevice(
    string employeeId,
    string serverUuid,
    string deviceUuid)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
                throw new Exception("EMPLOYEE_ID is required.");

            if (string.IsNullOrWhiteSpace(serverUuid))
                throw new Exception("SERVER_UUID is required.");

            if (string.IsNullOrWhiteSpace(deviceUuid))
                throw new Exception("DEVICE_UUID is required.");

            const string sql = @"
    SELECT TOP 1
           RegistrationId,
           EmployeeId,
           DeviceUUID,
           ServerUUID,
           IsVerified,
           isActive
    FROM HRMS_Device_Registration WITH (NOLOCK)
    WHERE EmployeeId = @EmployeeId
      AND ServerUUID = @ServerUUID
      AND DeviceUUID = @DeviceUUID
      AND isActive = 1
      AND IsVerified = 1
    ORDER BY RegistrationId DESC";

            using (var conn =
                   new SqlConnection(_sqlConnStr))
            using (var cmd =
                   new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue(
                    "@EmployeeId", employeeId);

                cmd.Parameters.AddWithValue(
                    "@ServerUUID", serverUuid);

                cmd.Parameters.AddWithValue(
                    "@DeviceUUID", deviceUuid);

                conn.Open();

                using (var reader =
                       cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }

        public string MakeAdmin(string employeeId, string isAppAdmin, string isSOLAdmin)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
                throw new Exception("EMPLOYEE_ID is required.");

            if (string.IsNullOrWhiteSpace(isAppAdmin))
                throw new Exception("isAppAdmin is required.");

            if (string.IsNullOrWhiteSpace(isSOLAdmin))
                throw new Exception("isSOLAdmin is required.");

            bool appAdmin = isAppAdmin.Equals("Y", StringComparison.OrdinalIgnoreCase) ? true : false;
            bool solAdmin = isSOLAdmin.Equals("Y", StringComparison.OrdinalIgnoreCase) ? true : false;

            string sql = @"
UPDATE HRMS_Device_Registration
SET
    isAdmin = @IsAdmin,
    AllowSOLUpdate = @AllowSOLUpdate
WHERE EmployeeId = @EmployeeId";

            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                cmd.Parameters.AddWithValue("@IsAdmin", appAdmin ? 1 : 0);
                cmd.Parameters.AddWithValue("@AllowSOLUpdate", solAdmin ? 1 : 0);

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                return JsonConvert.SerializeObject(new
                {
                    Status = rows > 0 ? "Success" : "Failure",
                    RowsAffected = rows,
                    EmployeeId = employeeId,
                    IsAdmin = appAdmin,
                    AllowSOLUpdate = solAdmin
                });
            }
        }

        public string UpdateAppVersion(
    string platform,
    string latestVersion,
    string minimumVersion,
    string minimumBuildNumber)
        {
            if (string.IsNullOrWhiteSpace(platform))
                throw new Exception("Platform is required.");

            const string sql = @"
UPDATE HRMS_APP_VERSION_MASTER
SET LatestVersion = @LatestVersion,
    MinimumVersion = @MinimumVersion,
    MinimumBuildNumber = @MinimumBuildNumber
WHERE Platform = @Platform
  AND IsActive = 1";

            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Platform", platform);
                cmd.Parameters.AddWithValue("@LatestVersion", latestVersion);
                cmd.Parameters.AddWithValue("@MinimumVersion", minimumVersion);
                cmd.Parameters.AddWithValue("@MinimumBuildNumber", minimumBuildNumber);

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                return JsonConvert.SerializeObject(new
                {
                    Status = rows > 0 ? "Success" : "Failure",
                    RowsAffected = rows,
                    Platform = platform
                });
            }
        }

        public string RemoveAdmin(string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
                throw new Exception("EMPLOYEE_ID is required.");

            const string sql = @"
UPDATE HRMS_Device_Registration
SET isAdmin = 0
WHERE EmployeeId = @EmployeeId
AND isActive = 1";

            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                return JsonConvert.SerializeObject(new
                {
                    Status = rows > 0 ? "Success" : "Failure",
                    RowsAffected = rows,
                    EmployeeId = employeeId
                });
            }
        }

        public string GetSolMaster(string solId)
        {
            if (string.IsNullOrWhiteSpace(solId))
                throw new Exception("SOL_ID is required.");

            const string sql = @"
SELECT *
FROM COMN_SOL_MASTER WITH (NOLOCK)
WHERE SOL_ID = @SOL_ID";

            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@SOL_ID", solId);

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    var table = new DataTable();
                    table.Load(reader);

                    return JsonConvert.SerializeObject(table);
                }
            }
        }


        public string SaveSolMaster(
    string solId,
    string solName,
    string latitude,
    string longitude,
    string allowedRange,
    string employeeId)
        {
            if (string.IsNullOrWhiteSpace(solId))
                throw new Exception("SOL_ID is required.");

            const string sql = @"
IF EXISTS (
    SELECT 1
    FROM COMN_SOL_MASTER
    WHERE SOL_ID = @SOL_ID
)
BEGIN
    UPDATE COMN_SOL_MASTER
    SET SOL_NAME = @SOL_NAME,
        LATITUDE = @LATITUDE,
        LONGITUDE = @LONGITUDE,
        AllowedRange = @AllowedRange,
        UPDATED_BY_EMPLOYEE_ID = @EMPLOYEE_ID,
        IS_UPDATED_BY_APP = 'Yes',
        UPDATED_BY_EMPLOYEE_ON = GETDATE()
    WHERE SOL_ID = @SOL_ID
END
ELSE
BEGIN
    INSERT INTO COMN_SOL_MASTER
    (
        SOL_ID,
        SOL_NAME,
        LATITUDE,
        LONGITUDE,
        AllowedRange,
        REC_STATUS,
        UPDATED_BY_EMPLOYEE_ID,
        IS_UPDATED_BY_APP,
        UPDATED_BY_EMPLOYEE_ON
    )
    VALUES
    (
        @SOL_ID,
        @SOL_NAME,
        @LATITUDE,
        @LONGITUDE,
        @AllowedRange,
        'ACTIVE',
        @EMPLOYEE_ID,
        'Yes',
        GETDATE()
    )
END";



            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@SOL_ID", solId);
                cmd.Parameters.AddWithValue("@SOL_NAME", solName);
                cmd.Parameters.AddWithValue("@LATITUDE", latitude);
                cmd.Parameters.AddWithValue("@LONGITUDE", longitude);
                cmd.Parameters.AddWithValue("@AllowedRange", allowedRange);
                cmd.Parameters.AddWithValue("@EMPLOYEE_ID", employeeId);

                conn.Open();

                cmd.ExecuteNonQuery();

                return JsonConvert.SerializeObject(new
                {
                    Status = "Success",
                    SOL_ID = solId
                });
            }
        }

        public string InsertSolMaster(
    string recStatus,
    string attendanceRange,
    string cirSolId,
    string updatedByEmployeeId,
    string isUpdatedByApp,
    string latitude,
    string latitude1,
    string latitude2,
    string latitude3,
    string latitude4,
    string longitude,
    string longitude1,
    string longitude2,
    string longitude3,
    string longitude4,
    string solId,
    string solName,
    string solSubType,
    string solType,
    string zonSolId,
    string allowedRange)
        {
            if (string.IsNullOrWhiteSpace(solId))
                throw new Exception("SOL_ID is required.");

            const string sql = @"
IF EXISTS (
    SELECT 1
    FROM COMN_SOL_MASTER
    WHERE SOL_ID = @SOL_ID
)
BEGIN
    UPDATE COMN_SOL_MASTER
    SET REC_STATUS = @REC_STATUS,
        ATTENDANCE_RANGE = @ATTENDANCE_RANGE,
        CIR_SOL_ID = @CIR_SOL_ID,
        UPDATED_BY_EMPLOYEE_ID = @UPDATED_BY_EMPLOYEE_ID,
        IS_UPDATED_BY_APP = @IS_UPDATED_BY_APP,
        LATITUDE = @LATITUDE,
        LATITUDE_1 = @LATITUDE_1,
        LATITUDE_2 = @LATITUDE_2,
        LATITUDE_3 = @LATITUDE_3,
        LATITUDE_4 = @LATITUDE_4,
        LONGITUDE = @LONGITUDE,
        LONGITUDE_1 = @LONGITUDE_1,
        LONGITUDE_2 = @LONGITUDE_2,
        LONGITUDE_3 = @LONGITUDE_3,
        LONGITUDE_4 = @LONGITUDE_4,
        SOL_NAME = @SOL_NAME,
        SOL_SUB_TYPE = @SOL_SUB_TYPE,
        SOL_TYPE = @SOL_TYPE,
        UPDATED_BY_EMPLOYEE_ON = GETDATE(),
        ZON_SOL_ID = @ZON_SOL_ID,
        AllowedRange = @AllowedRange
    WHERE SOL_ID = @SOL_ID
END
ELSE
BEGIN
    INSERT INTO COMN_SOL_MASTER
    (
        REC_STATUS,
        ATTENDANCE_RANGE,
        CIR_SOL_ID,
        UPDATED_BY_EMPLOYEE_ID,
        IS_UPDATED_BY_APP,
        LATITUDE,
        LATITUDE_1,
        LATITUDE_2,
        LATITUDE_3,
        LATITUDE_4,
        LONGITUDE,
        LONGITUDE_1,
        LONGITUDE_2,
        LONGITUDE_3,
        LONGITUDE_4,
        SOL_ID,
        SOL_NAME,
        SOL_SUB_TYPE,
        SOL_TYPE,
        UPDATED_BY_EMPLOYEE_ON,
        ZON_SOL_ID,
        AllowedRange
    )
    VALUES
    (
        @REC_STATUS,
        @ATTENDANCE_RANGE,
        @CIR_SOL_ID,
        @UPDATED_BY_EMPLOYEE_ID,
        @IS_UPDATED_BY_APP,
        @LATITUDE,
        @LATITUDE_1,
        @LATITUDE_2,
        @LATITUDE_3,
        @LATITUDE_4,
        @LONGITUDE,
        @LONGITUDE_1,
        @LONGITUDE_2,
        @LONGITUDE_3,
        @LONGITUDE_4,
        @SOL_ID,
        @SOL_NAME,
        @SOL_SUB_TYPE,
        @SOL_TYPE,
        GETDATE(),
        @ZON_SOL_ID,
        @AllowedRange
    )
END";

            using (var conn = new SqlConnection(_sqlConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue(
                    "@REC_STATUS",
                    string.IsNullOrWhiteSpace(recStatus)
                        ? "ACTIVE"
                        : recStatus);

                cmd.Parameters.AddWithValue(
                    "@ATTENDANCE_RANGE",
                    string.IsNullOrWhiteSpace(attendanceRange)
                        ? (object)DBNull.Value
                        : attendanceRange);

                cmd.Parameters.AddWithValue(
                    "@CIR_SOL_ID",
                    string.IsNullOrWhiteSpace(cirSolId)
                        ? (object)DBNull.Value
                        : cirSolId);

                cmd.Parameters.AddWithValue(
                    "@UPDATED_BY_EMPLOYEE_ID",
                    string.IsNullOrWhiteSpace(updatedByEmployeeId)
                        ? (object)DBNull.Value
                        : updatedByEmployeeId);

                cmd.Parameters.AddWithValue(
                    "@IS_UPDATED_BY_APP",
                    string.IsNullOrWhiteSpace(isUpdatedByApp)
                        ? "Yes"
                        : isUpdatedByApp);

                cmd.Parameters.AddWithValue(
                    "@LATITUDE",
                    string.IsNullOrWhiteSpace(latitude)
                        ? (object)DBNull.Value
                        : latitude);

                cmd.Parameters.AddWithValue(
                    "@LATITUDE_1",
                    string.IsNullOrWhiteSpace(latitude1)
                        ? (object)DBNull.Value
                        : latitude1);

                cmd.Parameters.AddWithValue(
                    "@LATITUDE_2",
                    string.IsNullOrWhiteSpace(latitude2)
                        ? (object)DBNull.Value
                        : latitude2);

                cmd.Parameters.AddWithValue(
                    "@LATITUDE_3",
                    string.IsNullOrWhiteSpace(latitude3)
                        ? (object)DBNull.Value
                        : latitude3);

                cmd.Parameters.AddWithValue(
                    "@LATITUDE_4",
                    string.IsNullOrWhiteSpace(latitude4)
                        ? (object)DBNull.Value
                        : latitude4);

                cmd.Parameters.AddWithValue(
                    "@LONGITUDE",
                    string.IsNullOrWhiteSpace(longitude)
                        ? (object)DBNull.Value
                        : longitude);

                cmd.Parameters.AddWithValue(
                    "@LONGITUDE_1",
                    string.IsNullOrWhiteSpace(longitude1)
                        ? (object)DBNull.Value
                        : longitude1);

                cmd.Parameters.AddWithValue(
                    "@LONGITUDE_2",
                    string.IsNullOrWhiteSpace(longitude2)
                        ? (object)DBNull.Value
                        : longitude2);

                cmd.Parameters.AddWithValue(
                    "@LONGITUDE_3",
                    string.IsNullOrWhiteSpace(longitude3)
                        ? (object)DBNull.Value
                        : longitude3);

                cmd.Parameters.AddWithValue(
                    "@LONGITUDE_4",
                    string.IsNullOrWhiteSpace(longitude4)
                        ? (object)DBNull.Value
                        : longitude4);

                cmd.Parameters.AddWithValue("@SOL_ID", solId);

                cmd.Parameters.AddWithValue(
                    "@SOL_NAME",
                    string.IsNullOrWhiteSpace(solName)
                        ? (object)DBNull.Value
                        : solName);

                cmd.Parameters.AddWithValue(
                    "@SOL_SUB_TYPE",
                    string.IsNullOrWhiteSpace(solSubType)
                        ? (object)DBNull.Value
                        : solSubType);

                cmd.Parameters.AddWithValue(
                    "@SOL_TYPE",
                    string.IsNullOrWhiteSpace(solType)
                        ? (object)DBNull.Value
                        : solType);

                cmd.Parameters.AddWithValue(
                    "@ZON_SOL_ID",
                    string.IsNullOrWhiteSpace(zonSolId)
                        ? (object)DBNull.Value
                        : zonSolId);

                cmd.Parameters.AddWithValue(
                    "@AllowedRange",
                    string.IsNullOrWhiteSpace(allowedRange)
                        ? (object)DBNull.Value
                        : allowedRange);

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                return JsonConvert.SerializeObject(new
                {
                    Status = "Success",
                    RowsAffected = rows,
                    SOL_ID = solId
                });
            }
        }



        public string UpdateSolMasterComprehensive(
            string recStatus,
            string attendanceRange,
            string cirSolId,
            string updatedByEmployeeId,
            string isUpdatedByApp,
            string latitude,
            string latitude1,
            string latitude2,
            string latitude3,
            string latitude4,
            string longitude,
            string longitude1,
            string longitude2,
            string longitude3,
            string longitude4,
            string solId,
            string solName,
            string solSubType,
            string solType,
            string zonSolId,
            string allowedRange)
        {
            if (string.IsNullOrWhiteSpace(solId))
                throw new Exception("SOL_ID is required.");

            const string sql = @"
    UPDATE COMN_SOL_MASTER
    SET
        REC_STATUS = @REC_STATUS,
        ATTENDANCE_RANGE = @ATTENDANCE_RANGE,
        CIR_SOL_ID = @CIR_SOL_ID,
        UPDATED_BY_EMPLOYEE_ID = @UPDATED_BY_EMPLOYEE_ID,
        IS_UPDATED_BY_APP = @IS_UPDATED_BY_APP,
        LATITUDE = @LATITUDE,
        LATITUDE_1 = @LATITUDE_1,
        LATITUDE_2 = @LATITUDE_2,
        LATITUDE_3 = @LATITUDE_3,
        LATITUDE_4 = @LATITUDE_4,
        LONGITUDE = @LONGITUDE,
        LONGITUDE_1 = @LONGITUDE_1,
        LONGITUDE_2 = @LONGITUDE_2,
        LONGITUDE_3 = @LONGITUDE_3,
        LONGITUDE_4 = @LONGITUDE_4,
        SOL_NAME = @SOL_NAME,
        SOL_SUB_TYPE = @SOL_SUB_TYPE,
        SOL_TYPE = @SOL_TYPE,
        UPDATED_BY_EMPLOYEE_ON = GETDATE(),
        ZON_SOL_ID = @ZON_SOL_ID,
        AllowedRange = @AllowedRange
    WHERE SOL_ID = @SOL_ID and IS_UPDATED_BY_APP!='Yes'";

            using (SqlConnection conn = new SqlConnection(_sqlConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@REC_STATUS", recStatus ?? "");
                cmd.Parameters.AddWithValue("@ATTENDANCE_RANGE", string.IsNullOrEmpty(attendanceRange) ? (object)DBNull.Value : Convert.ToInt32(attendanceRange));
                cmd.Parameters.AddWithValue("@CIR_SOL_ID", cirSolId ?? "");
                cmd.Parameters.AddWithValue("@UPDATED_BY_EMPLOYEE_ID", updatedByEmployeeId ?? "");
                cmd.Parameters.AddWithValue("@IS_UPDATED_BY_APP", isUpdatedByApp ?? "");
                cmd.Parameters.AddWithValue("@LATITUDE", Convert.ToDouble(latitude));
                cmd.Parameters.AddWithValue("@LATITUDE_1", string.IsNullOrEmpty(latitude1) ? (object)DBNull.Value : Convert.ToDouble(latitude1));
                cmd.Parameters.AddWithValue("@LATITUDE_2", string.IsNullOrEmpty(latitude2) ? (object)DBNull.Value : Convert.ToDouble(latitude2));
                cmd.Parameters.AddWithValue("@LATITUDE_3", string.IsNullOrEmpty(latitude3) ? (object)DBNull.Value : Convert.ToDouble(latitude3));
                cmd.Parameters.AddWithValue("@LATITUDE_4", string.IsNullOrEmpty(latitude4) ? (object)DBNull.Value : Convert.ToDouble(latitude4));

                cmd.Parameters.AddWithValue("@LONGITUDE", Convert.ToDouble(longitude));
                cmd.Parameters.AddWithValue("@LONGITUDE_1", string.IsNullOrEmpty(longitude1) ? (object)DBNull.Value : Convert.ToDouble(longitude1));
                cmd.Parameters.AddWithValue("@LONGITUDE_2", string.IsNullOrEmpty(longitude2) ? (object)DBNull.Value : Convert.ToDouble(longitude2));
                cmd.Parameters.AddWithValue("@LONGITUDE_3", string.IsNullOrEmpty(longitude3) ? (object)DBNull.Value : Convert.ToDouble(longitude3));
                cmd.Parameters.AddWithValue("@LONGITUDE_4", string.IsNullOrEmpty(longitude4) ? (object)DBNull.Value : Convert.ToDouble(longitude4));

                cmd.Parameters.AddWithValue("@SOL_ID", solId);
                cmd.Parameters.AddWithValue("@SOL_NAME", solName ?? "");
                cmd.Parameters.AddWithValue("@SOL_SUB_TYPE", solSubType ?? "");
                cmd.Parameters.AddWithValue("@SOL_TYPE", solType ?? "");
                cmd.Parameters.AddWithValue("@ZON_SOL_ID", zonSolId ?? "");
                cmd.Parameters.AddWithValue("@AllowedRange", string.IsNullOrEmpty(allowedRange) ? (object)DBNull.Value : Convert.ToInt32(allowedRange));

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                return JsonConvert.SerializeObject(new
                {
                    Status = rows > 0 ? "Success" : "Failure",
                    Message = rows > 0 ? "SOL Master updated successfully" : "No record updated"
                });
            }
        }

        public string ToggleSolUpdate(string solId, string isUpdatedByApp, string updatedByEmployeeId)
        {
            if (string.IsNullOrWhiteSpace(solId))
                throw new Exception("SOL_ID is required.");

            if (string.IsNullOrWhiteSpace(isUpdatedByApp))
                throw new Exception("IS_UPDATED_BY_APP is required.");

            const string sql = @"
UPDATE COMN_SOL_MASTER
SET
    IS_UPDATED_BY_APP = @IS_UPDATED_BY_APP,
    UPDATED_BY_EMPLOYEE_ID = @UPDATED_BY_EMPLOYEE_ID,
    UPDATED_BY_EMPLOYEE_ON = GETDATE()
WHERE SOL_ID = @SOL_ID";

            using (SqlConnection conn = new SqlConnection(_sqlConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@SOL_ID", solId);
                cmd.Parameters.AddWithValue("@IS_UPDATED_BY_APP", isUpdatedByApp);
                cmd.Parameters.AddWithValue("@UPDATED_BY_EMPLOYEE_ID", updatedByEmployeeId ?? "");

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                return JsonConvert.SerializeObject(new
                {
                    Status = rows > 0 ? "Success" : "Failure",
                    Message = rows > 0
                        ? (isUpdatedByApp == "No"
                            ? "SOL enabled for update"
                            : "SOL disabled for update")
                        : "No record updated",
                    SOL_ID = solId,
                    IS_UPDATED_BY_APP = isUpdatedByApp
                });
            }
        }

    }
}