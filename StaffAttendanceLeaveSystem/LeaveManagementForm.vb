Imports System.Data
Imports System.Drawing
Imports StaffAttendanceLeaveSystem.DataAccess

Public Partial Class LeaveManagementForm
    Private ReadOnly _repository As EmployeeRepository
    Private _leaveTable As DataTable

    Public Property AdminEmployeeId As Integer

    Public Sub New()
        InitializeComponent()
        _repository = EmployeeRepository.CreateFromConfiguration()
        ConfigureGrid()
    End Sub

    Private Sub ConfigureGrid()
        gridLeaveRequests.AutoGenerateColumns = False
        gridLeaveRequests.Columns.Clear()

        gridLeaveRequests.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "LeaveRequestID",
            .Name = "colLeaveRequestID",
            .Visible = False
        })

        gridLeaveRequests.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "EmployeeName",
            .HeaderText = "Employee",
            .FillWeight = 150,
            .Name = "colEmployee"
        })

        gridLeaveRequests.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "LeaveTypeName",
            .HeaderText = "Leave Type",
            .FillWeight = 120,
            .Name = "colLeaveType"
        })

        gridLeaveRequests.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "StartDate",
            .HeaderText = "Start",
            .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "d"},
            .Name = "colStartDate"
        })

        gridLeaveRequests.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "EndDate",
            .HeaderText = "End",
            .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "d"},
            .Name = "colEndDate"
        })

        gridLeaveRequests.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "TotalDays",
            .HeaderText = "Days",
            .FillWeight = 60,
            .Name = "colTotalDays"
        })

        gridLeaveRequests.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "Status",
            .HeaderText = "Status",
            .FillWeight = 90,
            .Name = "colStatus"
        })

        gridLeaveRequests.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "CreatedDate",
            .HeaderText = "Requested On",
            .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "g"},
            .FillWeight = 120,
            .Name = "colCreated"
        })

        gridLeaveRequests.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "Reason",
            .HeaderText = "Reason",
            .FillWeight = 180,
            .Name = "colReason"
        })

        gridLeaveRequests.Columns.Add(New DataGridViewTextBoxColumn With {
            .DataPropertyName = "Comments",
            .HeaderText = "Admin Notes",
            .FillWeight = 160,
            .Name = "colComments"
        })
    End Sub

    Private Async Sub LeaveManagementForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbRange.SelectedIndex = 2 'This Month
        cmbStatusFilter.SelectedIndex = 0
        dtpFrom.Value = Date.Today.AddDays(-7)
        dtpTo.Value = Date.Today
        Await RefreshDataAsync()
    End Sub

    Private Async Function RefreshDataAsync() As Task
        Try
            Dim range = ResolveDateRange()
            Dim search = txtSearch.Text.Trim()
            Dim status = If(cmbStatusFilter.SelectedItem Is Nothing, Nothing, cmbStatusFilter.SelectedItem.ToString())

            Dim summary = Await _repository.GetLeaveSummaryAsync(range.Item1, range.Item2)
            lblTotalValue.Text = summary.Total.ToString()
            lblPendingValue.Text = summary.Pending.ToString()
            lblApprovedValue.Text = summary.Approved.ToString()
            lblTodayValue.Text = summary.Today.ToString()

            _leaveTable = Await _repository.GetLeaveRequestsForAdminAsync(range.Item1, range.Item2, status, search)
            leaveBindingSource.DataSource = _leaveTable
            lblSelectedInfo.Text = "Select a request to review details"
            txtAdminComment.Clear()
            lblActionStatus.Text = String.Empty
        Catch ex As Exception
            MessageBox.Show($"Unable to load leave requests.{Environment.NewLine}{ex.Message}", "Leave", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Function ResolveDateRange() As Tuple(Of Date?, Date?)
        Dim fromDate As Date? = Nothing
        Dim toDate As Date? = Nothing
        Dim selected = If(cmbRange.SelectedItem Is Nothing, Nothing, cmbRange.SelectedItem.ToString())

        Select Case selected
            Case "Today"
                fromDate = Date.Today
                toDate = Date.Today
            Case "This Week"
                Dim diff = CInt(Date.Today.DayOfWeek) - CInt(DayOfWeek.Monday)
                If diff < 0 Then diff += 7
                fromDate = Date.Today.AddDays(-diff)
                toDate = fromDate.Value.AddDays(6)
            Case "This Month"
                fromDate = New Date(Date.Today.Year, Date.Today.Month, 1)
                toDate = fromDate.Value.AddMonths(1).AddDays(-1)
            Case "This Year"
                fromDate = New Date(Date.Today.Year, 1, 1)
                toDate = New Date(Date.Today.Year, 12, 31)
            Case "Custom"
                panelCustomRange.Visible = True
                fromDate = dtpFrom.Value.Date
                toDate = dtpTo.Value.Date
            Case Else
                fromDate = Nothing
                toDate = Nothing
        End Select

        panelCustomRange.Visible = (selected = "Custom")
        Return Tuple.Create(fromDate, toDate)
    End Function

    Private Async Sub btnApplyFilter_Click(sender As Object, e As EventArgs) Handles btnApplyFilter.Click
        Await RefreshDataAsync()
    End Sub

    Private Async Sub btnResetFilter_Click(sender As Object, e As EventArgs) Handles btnResetFilter.Click
        cmbRange.SelectedIndex = 2
        cmbStatusFilter.SelectedIndex = 0
        txtSearch.Clear()
        dtpFrom.Value = Date.Today.AddDays(-7)
        dtpTo.Value = Date.Today
        Await RefreshDataAsync()
    End Sub

    Private Async Sub cmbRange_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbRange.SelectedIndexChanged
        Dim selected = If(cmbRange.SelectedItem Is Nothing, Nothing, cmbRange.SelectedItem.ToString())
        If selected <> "Custom" Then
            panelCustomRange.Visible = False
        End If
        Await RefreshDataAsync()
    End Sub

    Private Sub gridLeaveRequests_SelectionChanged(sender As Object, e As EventArgs) Handles gridLeaveRequests.SelectionChanged
        If gridLeaveRequests.SelectedRows.Count = 0 Then
            Return
        End If

        Dim row = gridLeaveRequests.SelectedRows(0)
        Dim employee = Convert.ToString(row.Cells("colEmployee").Value)
        Dim leaveType = Convert.ToString(row.Cells("colLeaveType").Value)
        Dim status = Convert.ToString(row.Cells("colStatus").Value)
        lblSelectedInfo.Text = $"{employee} - {leaveType} ({status})"
        txtAdminComment.Text = Convert.ToString(row.Cells("colComments").Value)
        lblActionStatus.Text = String.Empty
    End Sub

    Private Async Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        Await UpdateLeaveStatusAsync("Approved")
    End Sub

    Private Async Sub btnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click
        If String.IsNullOrWhiteSpace(txtAdminComment.Text) Then
            ShowActionStatus("Please enter a reason before rejecting.", True)
            Return
        End If
        Await UpdateLeaveStatusAsync("Rejected")
    End Sub

    Private Async Function UpdateLeaveStatusAsync(newStatus As String) As Task
        If gridLeaveRequests.SelectedRows.Count = 0 Then
            ShowActionStatus("Select a request first.", True)
            Return
        End If

        If AdminEmployeeId <= 0 Then
            ShowActionStatus("Missing admin context. Please login again.", True)
            Return
        End If

        Dim idValue = gridLeaveRequests.SelectedRows(0).Cells("colLeaveRequestID").Value
        Dim requestId = Convert.ToInt32(idValue)
        Dim comment = txtAdminComment.Text.Trim()

        Try
            btnApprove.Enabled = False
            btnReject.Enabled = False
            Await _repository.UpdateLeaveStatusAsync(requestId, newStatus, AdminEmployeeId, comment)
            ShowActionStatus($"Leave {newStatus.ToLowerInvariant()}.", False)
            Await RefreshDataAsync()
        Catch ex As Exception
            ShowActionStatus($"Unable to update leave. {ex.Message}", True)
        Finally
            btnApprove.Enabled = True
            btnReject.Enabled = True
        End Try
    End Function

    Private Sub ShowActionStatus(message As String, isError As Boolean)
        lblActionStatus.ForeColor = If(isError, Color.FromArgb(211, 47, 47), Color.FromArgb(27, 94, 32))
        lblActionStatus.Text = message
    End Sub
End Class
