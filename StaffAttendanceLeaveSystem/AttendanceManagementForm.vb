Imports System.Data
Imports System.Drawing
Imports System.Linq
Imports StaffAttendanceLeaveSystem.DataAccess

Public Partial Class AttendanceManagementForm
    Private ReadOnly _repository As EmployeeRepository
    Private _attendanceTable As DataTable
    Private _currentAttendanceId As Integer?

    Public Sub New()
        InitializeComponent()
        _repository = EmployeeRepository.CreateFromConfiguration()
        ConfigureGrid()
    End Sub

    Private Sub ConfigureGrid()
        gridAttendance.AutoGenerateColumns = False
        gridAttendance.Columns.Clear()

        gridAttendance.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "AttendanceID",
            .HeaderText = "ID",
            .Name = "colAttendanceId",
            .Visible = False
        })

        gridAttendance.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "EmployeeID",
            .Name = "colEmployeeID",
            .Visible = False
        })

        gridAttendance.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "EmployeeCode",
            .HeaderText = "Code",
            .FillWeight = 80,
            .Name = "colEmployeeCode"
        })

        gridAttendance.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "FullName",
            .HeaderText = "Employee",
            .FillWeight = 150,
            .Name = "colFullName"
        })

        gridAttendance.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "AttendanceDate",
            .HeaderText = "Date",
            .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "d"},
            .FillWeight = 90,
            .Name = "colAttendanceDate"
        })

        gridAttendance.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "CheckInTime",
            .HeaderText = "Check In",
            .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "t"},
            .Name = "colCheckIn"
        })

        gridAttendance.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "CheckOutTime",
            .HeaderText = "Check Out",
            .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "t"},
            .Name = "colCheckOut"
        })

        gridAttendance.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "Status",
            .HeaderText = "Status",
            .FillWeight = 90,
            .Name = "colStatus"
        })

        gridAttendance.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "Notes",
            .HeaderText = "Notes",
            .FillWeight = 200,
            .Name = "colNotes"
        })
    End Sub

    Private Async Sub AttendanceManagementForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            cmbStatus.SelectedIndex = 0
            dtpFrom.Value = Date.Today.AddDays(-30)
            dtpTo.Value = Date.Today
            dtpRecordDate.Value = Date.Today

            Await LoadEmployeesAsync()
            Await LoadAttendanceAsync()
        Catch ex As Exception
            ShowFormStatus($"Unable to load attendance data. {ex.Message}", isError:=True)
        End Try
    End Sub

    Private Async Function LoadEmployeesAsync() As Task
        Dim table = Await _repository.GetEmployeeLookupsAsync()
        cmbEmployee.DataSource = table
        If table.Rows.Count > 0 Then
            cmbEmployee.SelectedIndex = 0
        End If
    End Function

    Private Async Function LoadAttendanceAsync() As Task
        Dim search = txtSearch.Text.Trim()
        Dim fromDate As Date? = Nothing
        Dim toDate As Date? = Nothing

        If chkDateRange.Checked Then
            fromDate = dtpFrom.Value.Date
            toDate = dtpTo.Value.Date
        End If

        _attendanceTable = Await _repository.SearchAttendanceAdminAsync(search, fromDate, toDate)
        attendanceBindingSource.DataSource = _attendanceTable
        UpdateSummary(_attendanceTable)
    End Function

    Private Sub UpdateSummary(table As DataTable)
        Dim total = table.Rows.Count
        Dim present = table.AsEnumerable().Count(Function(row) String.Equals(row.Field(Of String)("Status"), "Present", StringComparison.OrdinalIgnoreCase))
        Dim other = total - present

        lblTotalValue.Text = total.ToString()
        lblPresentValue.Text = present.ToString()
        lblOtherValue.Text = other.ToString()
    End Sub

    Private Async Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            Await LoadAttendanceAsync()
        Catch ex As Exception
            ShowFormStatus($"Unable to load attendance. {ex.Message}", isError:=True)
        End Try
    End Sub

    Private Async Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtSearch.Clear()
        chkDateRange.Checked = False
        Await LoadAttendanceAsync()
    End Sub

    Private Sub chkDateRange_CheckedChanged(sender As Object, e As EventArgs) Handles chkDateRange.CheckedChanged
        dtpFrom.Enabled = chkDateRange.Checked
        dtpTo.Enabled = chkDateRange.Checked
    End Sub

    Private Sub gridAttendance_SelectionChanged(sender As Object, e As EventArgs) Handles gridAttendance.SelectionChanged
        If gridAttendance.SelectedRows.Count = 0 Then
            Return
        End If

        Dim row = gridAttendance.SelectedRows(0)
        Dim idValue = row.Cells("colAttendanceId").Value
        _currentAttendanceId = If(idValue Is Nothing OrElse idValue Is DBNull.Value, CType(Nothing, Integer?), Convert.ToInt32(idValue))

        Dim employeeValue = row.Cells("colEmployeeID").Value
        If employeeValue IsNot Nothing AndAlso employeeValue IsNot DBNull.Value Then
            cmbEmployee.SelectedValue = Convert.ToInt32(employeeValue)
        End If
        dtpRecordDate.Value = Convert.ToDateTime(row.Cells("colAttendanceDate").Value)

        SetTimePickerValue(dtpCheckIn, row.Cells("colCheckIn").Value)
        SetTimePickerValue(dtpCheckOut, row.Cells("colCheckOut").Value)

        Dim status = Convert.ToString(row.Cells("colStatus").Value)
        If Not String.IsNullOrWhiteSpace(status) Then
            cmbStatus.SelectedItem = status
        End If

        txtNotes.Text = Convert.ToString(row.Cells("colNotes").Value)
    End Sub

    Private Sub SetTimePickerValue(picker As DateTimePicker, value As Object)
        If value Is Nothing OrElse value Is DBNull.Value Then
            picker.Checked = False
        Else
            Dim timeValue As TimeSpan
            If TypeOf value Is TimeSpan Then
                timeValue = CType(value, TimeSpan)
            Else
                timeValue = TimeSpan.Parse(value.ToString())
            End If
            picker.Value = Date.Today.Add(timeValue)
            picker.Checked = True
        End If
    End Sub

    Private Async Sub btnSaveAttendance_Click(sender As Object, e As EventArgs) Handles btnSaveAttendance.Click
        If cmbEmployee.SelectedValue Is Nothing Then
            ShowFormStatus("Select an employee before saving.", True)
            Return
        End If

        Dim record As New AttendanceRecordInput With {
            .AttendanceID = _currentAttendanceId,
            .EmployeeID = Convert.ToInt32(cmbEmployee.SelectedValue),
            .AttendanceDate = dtpRecordDate.Value.Date,
            .Status = Convert.ToString(cmbStatus.SelectedItem),
            .Notes = txtNotes.Text.Trim()
        }

        record.CheckInTime = GetTimeSpan(dtpCheckIn)
        record.CheckOutTime = GetTimeSpan(dtpCheckOut)

        Try
            btnSaveAttendance.Enabled = False
            Await _repository.SaveAttendanceRecordAsync(record)
            ShowFormStatus("Attendance saved successfully.", False)
            Await LoadAttendanceAsync()
            ClearForm()
        Catch ex As Exception
            ShowFormStatus($"Unable to save attendance. {ex.Message}", True)
        Finally
            btnSaveAttendance.Enabled = True
        End Try
    End Sub

    Private Function GetTimeSpan(picker As DateTimePicker) As TimeSpan?
        If Not picker.Checked Then
            Return Nothing
        End If
        Return picker.Value.TimeOfDay
    End Function

    Private Sub btnClearForm_Click(sender As Object, e As EventArgs) Handles btnClearForm.Click
        ClearForm()
    End Sub

    Private Sub ClearForm()
        _currentAttendanceId = Nothing
        dtpRecordDate.Value = Date.Today
        dtpCheckIn.Checked = False
        dtpCheckOut.Checked = False
        txtNotes.Clear()
        cmbStatus.SelectedIndex = 0
        ShowFormStatus(String.Empty, False)
    End Sub

    Private Sub ShowFormStatus(message As String, isError As Boolean)
        lblFormStatus.ForeColor = If(isError, Color.FromArgb(211, 47, 47), Color.FromArgb(27, 94, 32))
        lblFormStatus.Text = message
    End Sub
End Class
