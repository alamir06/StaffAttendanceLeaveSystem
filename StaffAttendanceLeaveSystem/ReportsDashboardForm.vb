Imports System.Data
Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Threading.Tasks
Imports StaffAttendanceLeaveSystem.DataAccess

Public Partial Class ReportsDashboardForm
    Private ReadOnly _repository As EmployeeRepository
    Private _currentReportTable As DataTable
    Private _isLoaded As Boolean

    Public Sub New()
        InitializeComponent()
        _repository = EmployeeRepository.CreateFromConfiguration()
    End Sub

    Private Async Sub ReportsDashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbDataset.SelectedIndex = 0
        cmbRange.SelectedIndex = 2
        UpdateStatusFilterOptions()
        dtpFrom.Value = Date.Today.AddDays(-7)
        dtpTo.Value = Date.Today
        _isLoaded = True
        Await RefreshReportsAsync()
    End Sub

    Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        If Not _isLoaded Then Return
        Await RefreshReportsAsync()
    End Sub

    Private Async Sub cmbDataset_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbDataset.SelectedIndexChanged
        UpdateStatusFilterOptions()
        If Not _isLoaded Then Return
        Await RefreshReportsAsync()
    End Sub

    Private Async Sub cmbRange_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbRange.SelectedIndexChanged
        Dim selected = If(cmbRange.SelectedItem Is Nothing, Nothing, cmbRange.SelectedItem.ToString())
        panelCustomRange.Visible = (selected = "Custom")
        If Not _isLoaded Then Return
        Await RefreshReportsAsync()
    End Sub

    Private Async Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        If _currentReportTable Is Nothing OrElse _currentReportTable.Rows.Count = 0 Then
            lblReportStatus.Text = "No rows to export."
            Return
        End If

        Using dialog As New SaveFileDialog()
            dialog.Filter = "CSV files (*.csv)|*.csv"
            dialog.FileName = $"{cmbDataset.SelectedItem}_Report_{Date.Today:yyyyMMdd}.csv"
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                ExportDataTableToCsv(_currentReportTable, dialog.FileName)
                lblReportStatus.Text = $"Exported {_currentReportTable.Rows.Count} row(s) to {Path.GetFileName(dialog.FileName)}."
            End If
        End Using
    End Sub

    Private Sub UpdateStatusFilterOptions()
        Dim previousSelection = If(cmbStatusFilter.SelectedItem Is Nothing, "", cmbStatusFilter.SelectedItem.ToString())
        cmbStatusFilter.Items.Clear()

        Dim dataset = If(cmbDataset.SelectedItem Is Nothing, Nothing, cmbDataset.SelectedItem.ToString())

        If String.Equals(dataset, "Attendance", StringComparison.OrdinalIgnoreCase) Then
            cmbStatusFilter.Items.AddRange(New Object() {"All", "Present", "Other"})
        Else
            cmbStatusFilter.Items.AddRange(New Object() {"All", "Pending", "Approved", "Rejected"})
        End If

        Dim index = cmbStatusFilter.Items.IndexOf(previousSelection)
        If index >= 0 Then
            cmbStatusFilter.SelectedIndex = index
        Else
            cmbStatusFilter.SelectedIndex = 0
        End If
    End Sub

    Private Async Function RefreshReportsAsync() As Task
        If cmbDataset.SelectedItem Is Nothing Then
            Return
        End If

        Try
            Dim range = ResolveDateRange()
            Dim search = txtSearch.Text.Trim()
            Dim status = If(cmbStatusFilter.SelectedItem Is Nothing, "All", cmbStatusFilter.SelectedItem.ToString())

            Dim attendanceSummaryTask = _repository.GetAttendanceSummaryAsync(range.Item1, range.Item2)
            Dim leaveSummaryTask = _repository.GetLeaveSummaryAsync(range.Item1, range.Item2)

            Await Task.WhenAll(attendanceSummaryTask, leaveSummaryTask)

            Dim attendanceSummary = attendanceSummaryTask.Result
            lblAttendanceTotalValue.Text = attendanceSummary.Total.ToString()
            lblAttendancePresentValue.Text = attendanceSummary.Present.ToString()

            Dim leaveSummary = leaveSummaryTask.Result
            lblLeavePendingValue.Text = leaveSummary.Pending.ToString()
            lblLeaveApprovedValue.Text = leaveSummary.Approved.ToString()

            Dim datasetName = cmbDataset.SelectedItem.ToString()
            If datasetName = "Attendance" Then
                Dim table = Await _repository.SearchAttendanceAdminAsync(search, range.Item1, range.Item2)
                _currentReportTable = ApplyAttendanceStatusFilter(table, status)
            Else
                Dim statusFilter = If(status = "All", Nothing, status)
                _currentReportTable = Await _repository.GetLeaveRequestsForAdminAsync(range.Item1, range.Item2, statusFilter, search)
            End If

            If _currentReportTable Is Nothing Then
                _currentReportTable = New DataTable()
            End If

            reportBindingSource.DataSource = _currentReportTable
            lblReportStatus.Text = $"Showing {_currentReportTable.Rows.Count} row(s) from {datasetName}."
        Catch ex As Exception
            _currentReportTable = New DataTable()
            reportBindingSource.DataSource = _currentReportTable
            lblReportStatus.Text = $"Unable to load reports: {ex.Message}"
        End Try
    End Function

    Private Function ApplyAttendanceStatusFilter(table As DataTable, status As String) As DataTable
        If table Is Nothing Then
            Return New DataTable()
        End If

        If String.IsNullOrWhiteSpace(status) OrElse status = "All" Then
            Return table
        End If

        Dim filtered = table.Clone()
        Dim rows = table.AsEnumerable().Where(Function(row)
                                                  Dim value = row.Field(Of String)("Status")
                                                  If status = "Present" Then
                                                      Return String.Equals(value, "Present", StringComparison.OrdinalIgnoreCase)
                                                  End If
                                                  Return Not String.Equals(value, "Present", StringComparison.OrdinalIgnoreCase)
                                              End Function)

        For Each r In rows
            filtered.ImportRow(r)
        Next

        Return filtered
    End Function

    Private Function ResolveDateRange() As Tuple(Of Date?, Date?)
        Dim fromDate As Date? = Nothing
        Dim toDate As Date? = Nothing
        Dim selection = If(cmbRange.SelectedItem Is Nothing, Nothing, cmbRange.SelectedItem.ToString())

        Select Case selection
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

        panelCustomRange.Visible = (selection = "Custom")
        Return Tuple.Create(fromDate, toDate)
    End Function

    Private Sub ExportDataTableToCsv(table As DataTable, filePath As String)
        Dim builder As New StringBuilder()

        Dim headers = table.Columns.Cast(Of DataColumn)().Select(Function(c) EscapeCsvValue(c.ColumnName))
        builder.AppendLine(String.Join(",", headers))

        For Each row As DataRow In table.Rows
            Dim values = table.Columns.Cast(Of DataColumn)().Select(Function(c) EscapeCsvValue(Convert.ToString(row(c))))
            builder.AppendLine(String.Join(",", values))
        Next

        File.WriteAllText(filePath, builder.ToString(), Encoding.UTF8)
    End Sub

    Private Function EscapeCsvValue(value As String) As String
        If value Is Nothing Then
            Return ""
        End If

        If value.Contains(ControlChars.Quote) OrElse value.Contains(",") OrElse value.Contains(Environment.NewLine) Then
            Dim escaped = value.Replace("""", """""")
            Return """" & escaped & """"
        End If

        Return value
    End Function
End Class
