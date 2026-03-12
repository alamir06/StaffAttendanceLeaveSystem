Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Threading.Tasks

Namespace DataAccess
    Public Class EmployeeRecord
        Public Property EmployeeID As Integer
        Public Property EmployeeCode As String
        Public Property FirstName As String
        Public Property LastName As String
        Public Property Email As String
        Public Property Username As String
        Public Property PasswordToken As String
        Public Property Role As String
        Public Property IsActive As Boolean
    End Class

    Public Class AttendanceRecordInput
        Public Property AttendanceID As Integer?
        Public Property EmployeeID As Integer
        Public Property AttendanceDate As Date
        Public Property CheckInTime As TimeSpan?
        Public Property CheckOutTime As TimeSpan?
        Public Property Status As String
        Public Property Notes As String
    End Class

    Public Class LeaveSummary
        Public Property Total As Integer
        Public Property Pending As Integer
        Public Property Approved As Integer
        Public Property Rejected As Integer
        Public Property Today As Integer
    End Class

    Public Class AttendanceSummary
        Public Property Total As Integer
        Public Property Present As Integer
        Public Property Other As Integer
        Public Property LastUpdated As Date?
    End Class

    Public Class AdminDashboardSummary
        Public Property TotalEmployees As Integer
        Public Property PresentCount As Integer
        Public Property AbsentCount As Integer
        Public Property PendingLeaves As Integer
        Public Property ApprovedLeaves As Integer
    End Class

    Public Class EmployeeDetails
        Public Property EmployeeID As Integer?
        Public Property EmployeeCode As String
        Public Property FirstName As String
        Public Property LastName As String
        Public Property Email As String
        Public Property Phone As String
        Public Property Department As String
        Public Property Position As String
        Public Property HireDate As Date
        Public Property Salary As Decimal?
        Public Property Username As String
        Public Property PasswordToken As String
        Public Property Role As String
        Public Property IsActive As Boolean
    End Class

    Public Class EmployeeRepository
        Private ReadOnly _connectionString As String

        Private Sub New(connectionString As String)
            _connectionString = connectionString
        End Sub

        Public Shared Function CreateFromConfiguration() As EmployeeRepository
            Dim settings = ConfigurationManager.ConnectionStrings("StaffAttendanceLeaveDB")
            If settings Is Nothing OrElse String.IsNullOrWhiteSpace(settings.ConnectionString) Then
                Throw New ConfigurationErrorsException("Missing connection string 'StaffAttendanceLeaveDB' in App.config.")
            End If

            Return New EmployeeRepository(settings.ConnectionString)
        End Function

        Public Async Function GetEmployeesAsync(Optional searchTerm As String = Nothing) As Task(Of DataTable)
            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "
SELECT EmployeeID,
       EmployeeCode,
       FirstName,
       LastName,
       (FirstName + ' ' + LastName) AS FullName,
       Email,
       Phone,
       Department,
       Position,
       HireDate,
       Salary,
       Username,
       Role,
       IsActive,
       CreatedDate
FROM Employees
WHERE (@Search IS NULL)
   OR (FirstName LIKE @LikeSearch OR LastName LIKE @LikeSearch OR EmployeeCode LIKE @LikeSearch OR Email LIKE @LikeSearch)
ORDER BY CreatedDate DESC;"

                Using cmd As New SqlCommand(sql, conn)
                    Dim likeValue As Object = If(String.IsNullOrWhiteSpace(searchTerm), DBNull.Value, $"%{searchTerm.Trim()}%")
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = If(likeValue Is DBNull.Value, DBNull.Value, searchTerm.Trim())
                    cmd.Parameters.Add("@LikeSearch", SqlDbType.NVarChar, 100).Value = likeValue

                    Await conn.OpenAsync().ConfigureAwait(False)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        Return table
                    End Using
                End Using
            End Using
        End Function

        Public Async Function UpdatePasswordAsync(employeeId As Integer, passwordToken As String) As Task
            If employeeId <= 0 Then
                Throw New ArgumentException("Invalid employee identifier.", NameOf(employeeId))
            End If

            If String.IsNullOrWhiteSpace(passwordToken) Then
                Throw New ArgumentException("Password token cannot be empty.", NameOf(passwordToken))
            End If

            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "UPDATE Employees SET Password = @Password WHERE EmployeeID = @EmployeeID;"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = passwordToken
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId

                    Await conn.OpenAsync().ConfigureAwait(False)
                    Await cmd.ExecuteNonQueryAsync().ConfigureAwait(False)
                End Using
            End Using
        End Function

        Public Async Function GetEmployeeByIdAsync(employeeId As Integer) As Task(Of EmployeeDetails)
            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "
SELECT TOP 1 EmployeeID,
       EmployeeCode,
       FirstName,
       LastName,
       Email,
       Phone,
       Department,
       Position,
       HireDate,
       Salary,
       Username,
       Password,
       Role,
       IsActive
FROM Employees
WHERE EmployeeID = @EmployeeID;"

                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId
                    Await conn.OpenAsync().ConfigureAwait(False)

                    Using reader = Await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow).ConfigureAwait(False)
                        If Await reader.ReadAsync().ConfigureAwait(False) Then
                            Return New EmployeeDetails With {
                                .EmployeeID = reader.GetInt32(0),
                                .EmployeeCode = reader.GetString(1),
                                .FirstName = reader.GetString(2),
                                .LastName = reader.GetString(3),
                                .Email = reader.GetString(4),
                                .Phone = If(reader.IsDBNull(5), Nothing, reader.GetString(5)),
                                .Department = If(reader.IsDBNull(6), Nothing, reader.GetString(6)),
                                .Position = If(reader.IsDBNull(7), Nothing, reader.GetString(7)),
                                .HireDate = reader.GetDateTime(8),
                                .Salary = If(reader.IsDBNull(9), CType(Nothing, Decimal?), reader.GetDecimal(9)),
                                .Username = reader.GetString(10),
                                .PasswordToken = reader.GetString(11),
                                .Role = reader.GetString(12),
                                .IsActive = reader.GetBoolean(13)
                            }
                        End If
                    End Using
                End Using
            End Using

            Return Nothing
        End Function

        Public Async Function InsertEmployeeAsync(details As EmployeeDetails) As Task(Of Integer)
            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "
INSERT INTO Employees
    (EmployeeCode, FirstName, LastName, Email, Phone, Department, Position, HireDate, Salary, Username, Password, Role, IsActive)
OUTPUT INSERTED.EmployeeID
VALUES
    (@EmployeeCode, @FirstName, @LastName, @Email, @Phone, @Department, @Position, @HireDate, @Salary, @Username, @Password, @Role, @IsActive);"

                Using cmd As New SqlCommand(sql, conn)
                    AddCommonParameters(cmd, details, includePassword:=True)
                    Await conn.OpenAsync().ConfigureAwait(False)
                    Dim newId = Await cmd.ExecuteScalarAsync().ConfigureAwait(False)
                    Return Convert.ToInt32(newId)
                End Using
            End Using
        End Function

        Public Async Function GetAdminDashboardSummaryAsync(rangeStart As Date, rangeEndExclusive As Date) As Task(Of AdminDashboardSummary)
            If rangeEndExclusive <= rangeStart Then
                Throw New ArgumentException("Range end must be greater than the start date.")
            End If

            Dim summary As New AdminDashboardSummary()

            Using conn As New SqlConnection(_connectionString)
                Await conn.OpenAsync().ConfigureAwait(False)

                Using cmdTotal As New SqlCommand("SELECT COUNT(*) FROM Employees WHERE IsActive = 1;", conn)
                    summary.TotalEmployees = Convert.ToInt32(Await cmdTotal.ExecuteScalarAsync().ConfigureAwait(False))
                End Using

                Const attendanceSql As String = "SELECT " & _
                                               "    ISNULL(SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END), 0) AS PresentCount," & _
                                               "    ISNULL(SUM(CASE WHEN Status = 'Present' THEN 0 ELSE 1 END), 0) AS OtherCount" & _
                                               " FROM Attendance" & _
                                               " WHERE AttendanceDate >= @StartDate AND AttendanceDate < @EndDate;"

                Using cmdAttendance As New SqlCommand(attendanceSql, conn)
                    cmdAttendance.Parameters.Add("@StartDate", SqlDbType.Date).Value = rangeStart.Date
                    cmdAttendance.Parameters.Add("@EndDate", SqlDbType.Date).Value = rangeEndExclusive.Date

                    Using reader = Await cmdAttendance.ExecuteReaderAsync(CommandBehavior.SingleRow).ConfigureAwait(False)
                        If Await reader.ReadAsync().ConfigureAwait(False) Then
                            summary.PresentCount = reader.GetInt32(0)
                            summary.AbsentCount = reader.GetInt32(1)
                        End If
                    End Using
                End Using

                Const leaveSql As String = "SELECT " & _
                                          "    ISNULL(SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END), 0) AS PendingCount," & _
                                          "    ISNULL(SUM(CASE WHEN Status = 'Approved' THEN 1 ELSE 0 END), 0) AS ApprovedCount" & _
                                          " FROM LeaveRequests" & _
                                          " WHERE CreatedDate >= @StartDate AND CreatedDate < @EndDate;"

                Using cmdLeave As New SqlCommand(leaveSql, conn)
                    cmdLeave.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = rangeStart
                    cmdLeave.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = rangeEndExclusive

                    Using reader = Await cmdLeave.ExecuteReaderAsync(CommandBehavior.SingleRow).ConfigureAwait(False)
                        If Await reader.ReadAsync().ConfigureAwait(False) Then
                            summary.PendingLeaves = reader.GetInt32(0)
                            summary.ApprovedLeaves = reader.GetInt32(1)
                        End If
                    End Using
                End Using
            End Using

            Return summary
        End Function

        Public Async Function UpdateEmployeeAsync(details As EmployeeDetails) As Task
            If Not details.EmployeeID.HasValue Then
                Throw New ArgumentException("EmployeeID is required for update.")
            End If

            Dim passwordClause = If(String.IsNullOrWhiteSpace(details.PasswordToken), "", ", Password = @Password")

            Dim sql As String = "
UPDATE Employees
SET EmployeeCode = @EmployeeCode,
    FirstName = @FirstName,
    LastName = @LastName,
    Email = @Email,
    Phone = @Phone,
    Department = @Department,
    Position = @Position,
    HireDate = @HireDate,
    Salary = @Salary,
    Username = @Username,
    Role = @Role,
    IsActive = @IsActive" & passwordClause & "
WHERE EmployeeID = @EmployeeID;"

            Using conn As New SqlConnection(_connectionString)
                Using cmd As New SqlCommand(sql, conn)
                    AddCommonParameters(cmd, details, includePassword:=Not String.IsNullOrWhiteSpace(details.PasswordToken))
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = details.EmployeeID.Value
                    Await conn.OpenAsync().ConfigureAwait(False)
                    Await cmd.ExecuteNonQueryAsync().ConfigureAwait(False)
                End Using
            End Using
        End Function

        Public Async Function DeleteEmployeeAsync(employeeId As Integer) As Task(Of Integer)
            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "DELETE FROM Employees WHERE EmployeeID = @EmployeeID;"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId
                    Await conn.OpenAsync().ConfigureAwait(False)
                    Return Await cmd.ExecuteNonQueryAsync().ConfigureAwait(False)
                End Using
            End Using
        End Function

        Public Async Function GetEmployeeByUsernameAsync(username As String) As Task(Of EmployeeRecord)
            If String.IsNullOrWhiteSpace(username) Then
                Return Nothing
            End If

            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "
SELECT TOP (1)
       EmployeeID,
       EmployeeCode,
       FirstName,
       LastName,
       Email,
       Username,
       Password,
       Role,
       IsActive
FROM Employees
WHERE Username = @Username;"

                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username
                    Await conn.OpenAsync().ConfigureAwait(False)

                    Using reader = Await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow).ConfigureAwait(False)
                        If Await reader.ReadAsync().ConfigureAwait(False) Then
                            Return New EmployeeRecord With {
                                .EmployeeID = reader.GetInt32(0),
                                .EmployeeCode = reader.GetString(1),
                                .FirstName = reader.GetString(2),
                                .LastName = reader.GetString(3),
                                .Email = reader.GetString(4),
                                .Username = reader.GetString(5),
                                .PasswordToken = reader.GetString(6),
                                .Role = reader.GetString(7),
                                .IsActive = If(reader.IsDBNull(8), True, reader.GetBoolean(8))
                            }
                        End If
                    End Using
                End Using
            End Using

            Return Nothing
        End Function

        Public Async Function GenerateEmployeeCodeAsync() As Task(Of String)
            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "SELECT ISNULL(MAX(EmployeeID), 0) + 1 FROM Employees;"
                Using cmd As New SqlCommand(sql, conn)
                    Await conn.OpenAsync().ConfigureAwait(False)
                    Dim nextNumber = Convert.ToInt32(Await cmd.ExecuteScalarAsync().ConfigureAwait(False))
                    Return $"EMP-{nextNumber:0000}"
                End Using
            End Using
        End Function

        Public Async Function GetEmployeeLookupsAsync(Optional includeInactive As Boolean = False) As Task(Of DataTable)
            Using conn As New SqlConnection(_connectionString)
                Dim sql As String = "SELECT EmployeeID, (FirstName + ' ' + LastName) AS FullName, EmployeeCode FROM Employees"
                If Not includeInactive Then
                    sql &= " WHERE IsActive = 1"
                End If
                sql &= " ORDER BY FirstName, LastName;"

                Using cmd As New SqlCommand(sql, conn)
                    Await conn.OpenAsync().ConfigureAwait(False)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        Return table
                    End Using
                End Using
            End Using
        End Function

        Public Async Function SearchAttendanceAdminAsync(searchTerm As String, fromDate As Date?, toDate As Date?) As Task(Of DataTable)
            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "SELECT a.AttendanceID," & _
                                      "       e.EmployeeID," & _
                                      "       (e.FirstName + ' ' + e.LastName) AS FullName," & _
                                      "       e.EmployeeCode," & _
                                      "       a.AttendanceDate," & _
                                      "       a.CheckInTime," & _
                                      "       a.CheckOutTime," & _
                                      "       a.Status," & _
                                      "       a.Notes" & _
                                      " FROM Attendance a" & _
                                      " INNER JOIN Employees e ON e.EmployeeID = a.EmployeeID" & _
                                      " WHERE ((@Search IS NULL) OR" & _
                                      "       (e.FirstName LIKE @LikeSearch OR e.LastName LIKE @LikeSearch OR e.EmployeeCode LIKE @LikeSearch))" & _
                                      "   AND (@FromDate IS NULL OR a.AttendanceDate >= @FromDate)" & _
                                      "   AND (@ToDate IS NULL OR a.AttendanceDate <= @ToDate)" & _
                                      " ORDER BY a.AttendanceDate DESC, e.FirstName, e.LastName;"

                Using cmd As New SqlCommand(sql, conn)
                    Dim likeValue As Object = If(String.IsNullOrWhiteSpace(searchTerm), DBNull.Value, $"%{searchTerm.Trim()}%")
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = If(likeValue Is DBNull.Value, DBNull.Value, searchTerm.Trim())
                    cmd.Parameters.Add("@LikeSearch", SqlDbType.NVarChar, 100).Value = likeValue
                    cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = If(fromDate.HasValue, fromDate.Value.Date, CType(DBNull.Value, Object))
                    cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value = If(toDate.HasValue, toDate.Value.Date, CType(DBNull.Value, Object))

                    Await conn.OpenAsync().ConfigureAwait(False)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        Return table
                    End Using
                End Using
            End Using
        End Function

        Public Async Function SaveAttendanceRecordAsync(record As AttendanceRecordInput) As Task(Of Integer)
            If record Is Nothing Then
                Throw New ArgumentNullException(NameOf(record))
            End If

            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "DECLARE @ExistingID INT;" & vbCrLf & _
                                      "IF @AttendanceID IS NOT NULL" & vbCrLf & _
                                      "    SET @ExistingID = @AttendanceID;" & vbCrLf & _
                                      "ELSE" & vbCrLf & _
                                      "    SELECT @ExistingID = AttendanceID FROM Attendance WHERE EmployeeID = @EmployeeID AND AttendanceDate = @AttendanceDate;" & vbCrLf & _
                                      "IF @ExistingID IS NULL" & vbCrLf & _
                                      "BEGIN" & vbCrLf & _
                                      "    INSERT INTO Attendance (EmployeeID, AttendanceDate, CheckInTime, CheckOutTime, Status, Notes)" & vbCrLf & _
                                      "    VALUES (@EmployeeID, @AttendanceDate, @CheckInTime, @CheckOutTime, @Status, @Notes);" & vbCrLf & _
                                      "    SET @ExistingID = SCOPE_IDENTITY();" & vbCrLf & _
                                      "END" & vbCrLf & _
                                      "ELSE" & vbCrLf & _
                                      "BEGIN" & vbCrLf & _
                                      "    UPDATE Attendance" & vbCrLf & _
                                      "    SET CheckInTime = @CheckInTime," & vbCrLf & _
                                      "        CheckOutTime = @CheckOutTime," & vbCrLf & _
                                      "        Status = @Status," & vbCrLf & _
                                      "        Notes = @Notes" & vbCrLf & _
                                      "    WHERE AttendanceID = @ExistingID;" & vbCrLf & _
                                      "END" & vbCrLf & _
                                      "SELECT @ExistingID;"

                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@AttendanceID", SqlDbType.Int).Value = If(record.AttendanceID.HasValue, CType(record.AttendanceID.Value, Object), DBNull.Value)
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = record.EmployeeID
                    cmd.Parameters.Add("@AttendanceDate", SqlDbType.Date).Value = record.AttendanceDate.Date

                    Dim checkIn = cmd.Parameters.Add("@CheckInTime", SqlDbType.Time)
                    checkIn.Value = If(record.CheckInTime.HasValue, CType(record.CheckInTime.Value, Object), DBNull.Value)

                    Dim checkOut = cmd.Parameters.Add("@CheckOutTime", SqlDbType.Time)
                    checkOut.Value = If(record.CheckOutTime.HasValue, CType(record.CheckOutTime.Value, Object), DBNull.Value)

                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = record.Status.Trim()
                    cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, -1).Value = If(String.IsNullOrWhiteSpace(record.Notes), CType(DBNull.Value, Object), record.Notes.Trim())

                    Await conn.OpenAsync().ConfigureAwait(False)
                    Dim id = Await cmd.ExecuteScalarAsync().ConfigureAwait(False)
                    Return Convert.ToInt32(id)
                End Using
            End Using
        End Function

        Public Async Function GetLeaveRequestsForAdminAsync(fromDate As Date?, toDate As Date?, statusFilter As String, searchTerm As String) As Task(Of DataTable)
            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "SELECT lr.LeaveRequestID," & _
                                      "       lr.EmployeeID," & _
                                      "       (e.FirstName + ' ' + e.LastName) AS EmployeeName," & _
                                      "       lt.LeaveTypeName," & _
                                      "       lr.StartDate," & _
                                      "       lr.EndDate," & _
                                      "       lr.TotalDays," & _
                                      "       lr.Status," & _
                                      "       lr.Reason," & _
                                      "       lr.ApprovedDate," & _
                                      "       lr.Comments," & _
                                      "       lr.CreatedDate" & _
                                      " FROM LeaveRequests lr" & _
                                      " INNER JOIN Employees e ON e.EmployeeID = lr.EmployeeID" & _
                                      " INNER JOIN LeaveTypes lt ON lt.LeaveTypeID = lr.LeaveTypeID" & _
                                      " WHERE (@Status IS NULL OR lr.Status = @Status)" & _
                                      "   AND (@FromDate IS NULL OR lr.CreatedDate >= @FromDate)" & _
                                      "   AND (@ToDate IS NULL OR lr.CreatedDate < DATEADD(day, 1, @ToDate))" & _
                                      "   AND (@Search IS NULL OR e.FirstName LIKE @LikeSearch OR e.LastName LIKE @LikeSearch OR lt.LeaveTypeName LIKE @LikeSearch)" & _
                                      " ORDER BY lr.CreatedDate DESC;"

                Using cmd As New SqlCommand(sql, conn)
                    Dim likeValue As Object = If(String.IsNullOrWhiteSpace(searchTerm), DBNull.Value, $"%{searchTerm.Trim()}%")
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = If(String.IsNullOrWhiteSpace(statusFilter) OrElse statusFilter.Equals("All", StringComparison.OrdinalIgnoreCase), CType(DBNull.Value, Object), statusFilter)
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = If(fromDate.HasValue, CType(fromDate.Value.Date, Object), DBNull.Value)
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = If(toDate.HasValue, CType(toDate.Value.Date, Object), DBNull.Value)
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = If(likeValue Is DBNull.Value, DBNull.Value, searchTerm.Trim())
                    cmd.Parameters.Add("@LikeSearch", SqlDbType.NVarChar, 100).Value = likeValue

                    Await conn.OpenAsync().ConfigureAwait(False)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        Return table
                    End Using
                End Using
            End Using
        End Function

        Public Async Function GetLeaveSummaryAsync(fromDate As Date?, toDate As Date?) As Task(Of LeaveSummary)
            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "SELECT" & _
                                      "   COUNT(*) AS Total," & _
                                      "   SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) AS PendingCount," & _
                                      "   SUM(CASE WHEN Status = 'Approved' THEN 1 ELSE 0 END) AS ApprovedCount," & _
                                      "   SUM(CASE WHEN Status = 'Rejected' THEN 1 ELSE 0 END) AS RejectedCount," & _
                                      "   SUM(CASE WHEN CAST(CreatedDate AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS TodayCount" & _
                                      " FROM LeaveRequests" & _
                                      " WHERE (@FromDate IS NULL OR CreatedDate >= @FromDate)" & _
                                      "   AND (@ToDate IS NULL OR CreatedDate < DATEADD(day, 1, @ToDate));"

                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = If(fromDate.HasValue, CType(fromDate.Value.Date, Object), DBNull.Value)
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = If(toDate.HasValue, CType(toDate.Value.Date, Object), DBNull.Value)

                    Await conn.OpenAsync().ConfigureAwait(False)
                    Using reader = Await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow).ConfigureAwait(False)
                        Dim summary As New LeaveSummary()
                        If Await reader.ReadAsync().ConfigureAwait(False) Then
                            summary.Total = If(reader.IsDBNull(0), 0, reader.GetInt32(0))
                            summary.Pending = If(reader.IsDBNull(1), 0, reader.GetInt32(1))
                            summary.Approved = If(reader.IsDBNull(2), 0, reader.GetInt32(2))
                            summary.Rejected = If(reader.IsDBNull(3), 0, reader.GetInt32(3))
                            summary.Today = If(reader.IsDBNull(4), 0, reader.GetInt32(4))
                        End If
                        Return summary
                    End Using
                End Using
            End Using
        End Function

        Public Async Function UpdateLeaveStatusAsync(leaveRequestId As Integer, newStatus As String, adminEmployeeId As Integer, comments As String) As Task
            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "UPDATE LeaveRequests" & _
                                      " SET Status = @Status," & _
                                      "     ApprovedBy = @ApprovedBy," & _
                                      "     ApprovedDate = GETDATE()," & _
                                      "     Comments = @Comments" & _
                                      " WHERE LeaveRequestID = @LeaveRequestID;"

                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = newStatus
                    cmd.Parameters.Add("@ApprovedBy", SqlDbType.Int).Value = adminEmployeeId
                    cmd.Parameters.Add("@Comments", SqlDbType.NVarChar, -1).Value = If(String.IsNullOrWhiteSpace(comments), CType(DBNull.Value, Object), comments.Trim())
                    cmd.Parameters.Add("@LeaveRequestID", SqlDbType.Int).Value = leaveRequestId

                    Await conn.OpenAsync().ConfigureAwait(False)
                    Await cmd.ExecuteNonQueryAsync().ConfigureAwait(False)
                End Using
            End Using
        End Function

        Public Async Function GetAttendanceSummaryAsync(fromDate As Date?, toDate As Date?) As Task(Of AttendanceSummary)
            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "SELECT" & _
                                      "   COUNT(*) AS Total," & _
                                      "   SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END) AS PresentCount," & _
                                      "   MAX(AttendanceDate) AS LastDay" & _
                                      " FROM Attendance" & _
                                      " WHERE (@FromDate IS NULL OR AttendanceDate >= @FromDate)" & _
                                      "   AND (@ToDate IS NULL OR AttendanceDate <= @ToDate);"

                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = If(fromDate.HasValue, CType(fromDate.Value.Date, Object), DBNull.Value)
                    cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value = If(toDate.HasValue, CType(toDate.Value.Date, Object), DBNull.Value)

                    Await conn.OpenAsync().ConfigureAwait(False)
                    Using reader = Await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow).ConfigureAwait(False)
                        Dim summary As New AttendanceSummary()
                        If Await reader.ReadAsync().ConfigureAwait(False) Then
                            summary.Total = If(reader.IsDBNull(0), 0, reader.GetInt32(0))
                            summary.Present = If(reader.IsDBNull(1), 0, reader.GetInt32(1))
                            Dim lastDate = If(reader.IsDBNull(2), CType(Nothing, Date?), reader.GetDateTime(2))
                            summary.LastUpdated = lastDate
                            summary.Other = summary.Total - summary.Present
                        End If
                        Return summary
                    End Using
                End Using
            End Using
        End Function

        Public Async Function GetAttendanceAsync(employeeId As Integer, Optional daysBack As Integer = 30) As Task(Of DataTable)
            If employeeId <= 0 Then
                Return New DataTable()
            End If

            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "SELECT AttendanceDate, CheckInTime, CheckOutTime, Status, Notes " & _
                                      "FROM Attendance " & _
                                      "WHERE EmployeeID = @EmployeeID " & _
                                      "  AND AttendanceDate >= @FromDate " & _
                                      "ORDER BY AttendanceDate DESC;"

                Using cmd As New SqlCommand(sql, conn)
                    Dim fromDate = DateTime.Today.AddDays(-Math.Abs(daysBack)).Date
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId
                    cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate

                    Await conn.OpenAsync().ConfigureAwait(False)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        Return table
                    End Using
                End Using
            End Using
        End Function

        Public Async Function GetLeaveBalancesAsync(employeeId As Integer) As Task(Of DataTable)
            If employeeId <= 0 Then
                Return New DataTable()
            End If

            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "SELECT lb.BalanceID, lb.Year, lt.LeaveTypeName, lb.TotalDays, lb.UsedDays, lb.RemainingDays " & _
                                      "FROM LeaveBalance lb " & _
                                      "INNER JOIN LeaveTypes lt ON lb.LeaveTypeID = lt.LeaveTypeID " & _
                                      "WHERE lb.EmployeeID = @EmployeeID " & _
                                      "ORDER BY lb.Year DESC, lt.LeaveTypeName;"

                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId

                    Await conn.OpenAsync().ConfigureAwait(False)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        Return table
                    End Using
                End Using
            End Using
        End Function

        Public Async Function GetLeaveRequestsAsync(employeeId As Integer, Optional maxRows As Integer = 50) As Task(Of DataTable)
            If employeeId <= 0 Then
                Return New DataTable()
            End If

            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "SELECT TOP (@MaxRows) lr.LeaveRequestID, lt.LeaveTypeName, lr.StartDate, lr.EndDate, lr.TotalDays, " & _
                                      "       lr.Status, lr.ApprovedDate, lr.Comments, lr.CreatedDate " & _
                                      "FROM LeaveRequests lr " & _
                                      "INNER JOIN LeaveTypes lt ON lr.LeaveTypeID = lt.LeaveTypeID " & _
                                      "WHERE lr.EmployeeID = @EmployeeID " & _
                                      "ORDER BY lr.CreatedDate DESC;"

                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId
                    cmd.Parameters.Add("@MaxRows", SqlDbType.Int).Value = Math.Max(1, maxRows)

                    Await conn.OpenAsync().ConfigureAwait(False)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        Return table
                    End Using
                End Using
            End Using
        End Function

        Public Async Function GetLeaveTypesAsync(Optional includeInactive As Boolean = False) As Task(Of DataTable)
            Using conn As New SqlConnection(_connectionString)
                Dim sql As String = "SELECT LeaveTypeID, LeaveTypeName FROM LeaveTypes"
                If Not includeInactive Then
                    sql &= " WHERE IsActive = 1"
                End If
                sql &= " ORDER BY LeaveTypeName;"

                Using cmd As New SqlCommand(sql, conn)
                    Await conn.OpenAsync().ConfigureAwait(False)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        Return table
                    End Using
                End Using
            End Using
        End Function

        Public Async Function SubmitLeaveRequestAsync(employeeId As Integer, leaveTypeId As Integer, startDate As Date, endDate As Date, totalDays As Integer, reason As String) As Task(Of Integer)
            If employeeId <= 0 OrElse leaveTypeId <= 0 Then
                Throw New ArgumentException("Missing employee or leave type for leave request.")
            End If

            Using conn As New SqlConnection(_connectionString)
                Const sql As String = "INSERT INTO LeaveRequests " & _
                                      "    (EmployeeID, LeaveTypeID, StartDate, EndDate, TotalDays, Reason, Status, CreatedDate) " & _
                                      "OUTPUT INSERTED.LeaveRequestID " & _
                                      "VALUES " & _
                                      "    (@EmployeeID, @LeaveTypeID, @StartDate, @EndDate, @TotalDays, @Reason, 'Pending', GETDATE());"

                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId
                    cmd.Parameters.Add("@LeaveTypeID", SqlDbType.Int).Value = leaveTypeId
                    cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate.Date
                    cmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = endDate.Date
                    cmd.Parameters.Add("@TotalDays", SqlDbType.Int).Value = Math.Max(1, totalDays)
                    Dim reasonValue As Object = If(String.IsNullOrWhiteSpace(reason), DBNull.Value, reason.Trim())
                    Dim reasonParam = cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, -1)
                    reasonParam.Value = reasonValue

                    Await conn.OpenAsync().ConfigureAwait(False)
                    Dim newId = Await cmd.ExecuteScalarAsync().ConfigureAwait(False)
                    Return Convert.ToInt32(newId)
                End Using
            End Using
        End Function

        Private Shared Sub AddCommonParameters(cmd As SqlCommand, details As EmployeeDetails, includePassword As Boolean)
            cmd.Parameters.Add("@EmployeeCode", SqlDbType.NVarChar, 20).Value = details.EmployeeCode.Trim()
            cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = details.FirstName.Trim()
            cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = details.LastName.Trim()
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = details.Email.Trim()
            cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = If(String.IsNullOrWhiteSpace(details.Phone), CType(DBNull.Value, Object), details.Phone.Trim())
            cmd.Parameters.Add("@Department", SqlDbType.NVarChar, 50).Value = If(String.IsNullOrWhiteSpace(details.Department), CType(DBNull.Value, Object), details.Department.Trim())
            cmd.Parameters.Add("@Position", SqlDbType.NVarChar, 50).Value = If(String.IsNullOrWhiteSpace(details.Position), CType(DBNull.Value, Object), details.Position.Trim())
            cmd.Parameters.Add("@HireDate", SqlDbType.Date).Value = details.HireDate.Date

            Dim salaryParam = cmd.Parameters.Add("@Salary", SqlDbType.Decimal)
            salaryParam.Precision = 10
            salaryParam.Scale = 2
            salaryParam.Value = If(details.Salary.HasValue, details.Salary.Value, CType(DBNull.Value, Object))

            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = details.Username.Trim()
            If includePassword Then
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = details.PasswordToken
            End If
            cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = details.Role.Trim()
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = details.IsActive
        End Sub
    End Class
End Namespace