Imports System.Data
Imports StaffAttendanceLeaveSystem.DataAccess
Imports StaffAttendanceLeaveSystem.Security

Public Class AdminDashboard
    Private _currentUser As EmployeeRecord
    Private _activeContentForm As Form

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Property CurrentUser As EmployeeRecord
        Get
            Return _currentUser
        End Get
        Set(value As EmployeeRecord)
            _currentUser = value
            UpdateWelcomeMessage()
        End Set
    End Property

    Private Sub AdminDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UpdateWelcomeMessage()
        UpdateDateTimeDisplay()

        If dateTimer IsNot Nothing Then
            dateTimer.Interval = 60000
            dateTimer.Start()
        End If

        btnDashboard.PerformClick()
    End Sub

    Private Sub dateTimer_Tick(sender As Object, e As EventArgs) Handles dateTimer.Tick
        UpdateDateTimeDisplay()
    End Sub

    Private Sub UpdateDateTimeDisplay()
        If lblDateTime IsNot Nothing Then
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  hh:mm tt")
        End If
    End Sub

    Private Sub UpdateWelcomeMessage()
        If ellText Is Nothing Then Return

        If _currentUser Is Nothing Then
            ellText.Text = "Welcome"
        Else
            ellText.Text = $"Welcome, {_currentUser.FirstName} {_currentUser.LastName}"
        End If
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        Dim overview As New AdminOverviewDashboardForm()
        If _currentUser IsNot Nothing Then
            overview.CurrentUser = _currentUser
        End If

        ShowContent(overview)
    End Sub

    Private Sub btnEmployee_Click(sender As Object, e As EventArgs) Handles btnEmployee.Click
        ShowContent(New EmployeeManagementForm())
    End Sub

    Private Sub btnAttendance_Click(sender As Object, e As EventArgs) Handles btnAttendance.Click
        ShowContent(New AttendanceManagementForm())
    End Sub

    Private Sub btnLeave_Click(sender As Object, e As EventArgs) Handles btnLeave.Click
        Dim leaveForm As New LeaveManagementForm()
        If _currentUser IsNot Nothing Then
            leaveForm.AdminEmployeeId = _currentUser.EmployeeID
        End If
        ShowContent(leaveForm)
    End Sub

    Private Sub btnReport_Click(sender As Object, e As EventArgs) Handles btnReport.Click
        ShowContent(New ReportsDashboardForm())
    End Sub

    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
        Dim settingsForm As New AdminSettingsForm()
        settingsForm.CurrentUser = _currentUser
        ShowContent(settingsForm)
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If dateTimer IsNot Nothing Then
            dateTimer.Stop()
        End If

        Close()
    End Sub

    Private Sub ShowContent(form As Form)
        If Panel3 Is Nothing Then
            form.Dispose()
            Return
        End If

        If _activeContentForm IsNot Nothing Then
            _activeContentForm.Close()
            _activeContentForm.Dispose()
        End If

        _activeContentForm = form
        form.TopLevel = False
        form.FormBorderStyle = FormBorderStyle.None
        form.Dock = DockStyle.Fill

        Panel3.Controls.Clear()
        Panel3.Controls.Add(form)
        form.Show()
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        If dateTimer IsNot Nothing Then
            dateTimer.Stop()
        End If

        If _activeContentForm IsNot Nothing Then
            _activeContentForm.Close()
            _activeContentForm.Dispose()
            _activeContentForm = Nothing
        End If

        MyBase.OnFormClosed(e)
    End Sub
End Class

Public Class AdminOverviewDashboardForm
    Inherits Form

    Private Structure DateRange
        Public Property StartDate As Date
        Public Property EndDate As Date
    End Structure

    Private ReadOnly employeeRepository As EmployeeRepository
    Private ReadOnly cardValues As Dictionary(Of String, Label)
    Private lblSubtitle As Label
    Private lblUpdated As Label
    Private lblStatus As Label
    Private cmbRange As ComboBox
    Private btnRefresh As Button
    Private customRangePanel As FlowLayoutPanel
    Private dtpRangeFrom As DateTimePicker
    Private dtpRangeTo As DateTimePicker
    Private gridEmployees As DataGridView
    Private txtEmployeeSearch As TextBox
    Private ReadOnly employeeBindingSource As BindingSource
    Private allEmployees As DataTable
    Private isInitialized As Boolean
    Private isRefreshing As Boolean
    Private _currentUser As EmployeeRecord

    Public Sub New()
        employeeRepository = EmployeeRepository.CreateFromConfiguration()
        cardValues = New Dictionary(Of String, Label)(StringComparer.OrdinalIgnoreCase)
        employeeBindingSource = New BindingSource()
        allEmployees = New DataTable()
        BuildLayout()
    End Sub

    Public Property CurrentUser As EmployeeRecord
        Get
            Return _currentUser
        End Get
        Set(value As EmployeeRecord)
            _currentUser = value
            UpdateSubtitle()
        End Set
    End Property

    Private Sub BuildLayout()
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(241, 245, 249)
        FormBorderStyle = FormBorderStyle.None
        ControlBox = False

        Dim rootLayout = New TableLayoutPanel With {
            .ColumnCount = 1,
            .Dock = DockStyle.Fill,
            .RowCount = 4
        }
        rootLayout.RowStyles.Add(New RowStyle())
        rootLayout.RowStyles.Add(New RowStyle())
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        rootLayout.RowStyles.Add(New RowStyle())
        Controls.Add(rootLayout)

        Dim headerPanel = New Panel With {
            .BackColor = Color.White,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(20),
            .Margin = New Padding(20, 20, 20, 10)
        }
        rootLayout.Controls.Add(headerPanel, 0, 0)

        Dim headerLayout = New TableLayoutPanel With {
            .ColumnCount = 2,
            .Dock = DockStyle.Fill
        }
        headerLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        headerLayout.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        headerPanel.Controls.Add(headerLayout)

        Dim titleLayout = New TableLayoutPanel With {
            .ColumnCount = 1,
            .Dock = DockStyle.Fill,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink
        }
        headerLayout.Controls.Add(titleLayout, 0, 0)

        Dim lblTitle = New Label With {
            .AutoSize = True,
            .Font = New Font("Times New Roman", 20.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(24, 44, 76),
            .Margin = New Padding(0, 0, 0, 5),
            .Text = "Organization pulse"
        }
        lblTitle.Anchor = AnchorStyles.Left
        titleLayout.Controls.Add(lblTitle, 0, 0)

        lblSubtitle = New Label With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(90, 90, 90)
        }
        titleLayout.Controls.Add(lblSubtitle, 0, 1)

        Dim filterLayout = New TableLayoutPanel With {
            .ColumnCount = 1,
            .AutoSize = True,
            .Dock = DockStyle.Fill
        }
        filterLayout.RowStyles.Add(New RowStyle())
        filterLayout.RowStyles.Add(New RowStyle())
        filterLayout.RowStyles.Add(New RowStyle())
        headerLayout.Controls.Add(filterLayout, 1, 0)

        Dim lblRangeCaption = New Label With {
            .Text = "Time range",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .AutoSize = True
        }
        filterLayout.Controls.Add(lblRangeCaption, 0, 0)

        Dim rangeControls = New FlowLayoutPanel With {
            .FlowDirection = FlowDirection.LeftToRight,
            .AutoSize = True,
            .WrapContents = False,
            .Margin = New Padding(0, 5, 0, 5)
        }
        filterLayout.Controls.Add(rangeControls, 0, 1)

        cmbRange = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Width = 160
        }
        rangeControls.Controls.Add(cmbRange)

        customRangePanel = New FlowLayoutPanel With {
            .FlowDirection = FlowDirection.LeftToRight,
            .AutoSize = True,
            .Visible = False,
            .Padding = New Padding(0),
            .Margin = New Padding(10, 0, 10, 0)
        }
        rangeControls.Controls.Add(customRangePanel)

        Dim lblCustomFrom = New Label With {
            .Text = "From",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(95, 95, 95),
            .AutoSize = True,
            .Margin = New Padding(0, 4, 5, 0)
        }
        customRangePanel.Controls.Add(lblCustomFrom)

        dtpRangeFrom = New DateTimePicker With {
            .Format = DateTimePickerFormat.[Short],
            .Width = 130,
            .Margin = New Padding(0, 0, 10, 0)
        }
        customRangePanel.Controls.Add(dtpRangeFrom)

        Dim lblCustomTo = New Label With {
            .Text = "To",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(95, 95, 95),
            .AutoSize = True,
            .Margin = New Padding(0, 4, 5, 0)
        }
        customRangePanel.Controls.Add(lblCustomTo)

        dtpRangeTo = New DateTimePicker With {
            .Format = DateTimePickerFormat.[Short],
            .Width = 130
        }
        customRangePanel.Controls.Add(dtpRangeTo)
        dtpRangeFrom.Value = Date.Today.AddDays(-6)
        dtpRangeTo.Value = Date.Today
        AddHandler dtpRangeFrom.ValueChanged, AddressOf OnCustomRangeChanged
        AddHandler dtpRangeTo.ValueChanged, AddressOf OnCustomRangeChanged

        btnRefresh = New Button With {
            .Text = "Refresh",
            .BackColor = Color.FromArgb(35, 74, 128),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Width = 120,
            .Margin = New Padding(10, 0, 0, 0)
        }
        btnRefresh.FlatAppearance.BorderSize = 0
        rangeControls.Controls.Add(btnRefresh)

        lblUpdated = New Label With {
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(90, 90, 90),
            .AutoSize = True,
            .Margin = New Padding(0, 5, 0, 0)
        }
        filterLayout.Controls.Add(lblUpdated, 0, 2)

        Dim cardsPanel = New FlowLayoutPanel With {
            .Dock = DockStyle.Fill,
            .AutoSize = True,
            .Margin = New Padding(20, 0, 20, 10)
        }
        cardsPanel.WrapContents = True
        rootLayout.Controls.Add(cardsPanel, 0, 1)

        cardsPanel.Controls.Add(CreateCard("Total staff", Color.FromArgb(26, 95, 180), Color.White, "Total"))
        cardsPanel.Controls.Add(CreateCard("Total present", Color.FromArgb(30, 136, 84), Color.White, "Present"))
        cardsPanel.Controls.Add(CreateCard("Total absent", Color.FromArgb(211, 47, 47), Color.White, "Absent"))
        cardsPanel.Controls.Add(CreateCard("Pending leave", Color.FromArgb(255, 160, 0), Color.FromArgb(77, 40, 0), "Pending"))
        cardsPanel.Controls.Add(CreateCard("Approved leave", Color.FromArgb(103, 58, 183), Color.White, "Approved"))

        Dim gridPanel = New Panel With {
            .BackColor = Color.White,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(20),
            .Margin = New Padding(20, 0, 20, 10)
        }
        rootLayout.Controls.Add(gridPanel, 0, 2)

        Dim gridHeader = New TableLayoutPanel With {
            .ColumnCount = 2,
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .Padding = New Padding(0, 0, 0, 10)
        }
        gridHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        gridHeader.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        gridPanel.Controls.Add(gridHeader)

        Dim lblGridTitle = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(24, 44, 76),
            .Margin = New Padding(0),
            .Text = "Employee directory snapshot"
        }
        lblGridTitle.Anchor = AnchorStyles.Left
        gridHeader.Controls.Add(lblGridTitle, 0, 0)

        Dim searchLayout = New FlowLayoutPanel With {
            .AutoSize = True,
            .FlowDirection = FlowDirection.TopDown,
            .Margin = New Padding(0)
        }
        gridHeader.Controls.Add(searchLayout, 1, 0)

        Dim lblSearchCaption = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(95, 95, 95),
            .Text = "Search users"
        }
        searchLayout.Controls.Add(lblSearchCaption)

        Dim searchBoxContainer = New Panel With {
            .BackColor = Color.FromArgb(248, 250, 252),
            .BorderStyle = BorderStyle.FixedSingle,
            .Padding = New Padding(10, 6, 10, 6),
            .Margin = New Padding(0, 5, 0, 0),
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink
        }
        searchLayout.Controls.Add(searchBoxContainer)

        txtEmployeeSearch = New TextBox With {
            .BorderStyle = BorderStyle.None,
            .BackColor = searchBoxContainer.BackColor,
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Regular),
            .Width = 220,
            .Margin = New Padding(0)
        }
        txtEmployeeSearch.Dock = DockStyle.Fill
        searchBoxContainer.Controls.Add(txtEmployeeSearch)
        AddHandler txtEmployeeSearch.TextChanged, AddressOf OnSearchTextChanged

        gridEmployees = New DataGridView With {
            .Dock = DockStyle.Fill,
            .BackgroundColor = Color.White,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .RowHeadersVisible = False,
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        }
        gridEmployees.DataSource = employeeBindingSource
        gridPanel.Controls.Add(gridEmployees)
        gridHeader.BringToFront()

        lblStatus = New Label With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(95, 95, 95),
            .Margin = New Padding(20, 0, 20, 20)
        }
        rootLayout.Controls.Add(lblStatus, 0, 3)

        AddHandler Load, AddressOf AdminOverviewDashboardForm_Load
        AddHandler cmbRange.SelectedIndexChanged, AddressOf OnRangeChanged
        AddHandler btnRefresh.Click, AddressOf OnRefreshClicked
    End Sub

    Private Function CreateCard(title As String, background As Color, valueColor As Color, key As String) As Panel
        Dim card = New Panel With {
            .BackColor = background,
            .Padding = New Padding(16),
            .Margin = New Padding(0, 0, 15, 15),
            .Size = New Size(180, 125)
        }

        Dim titleLabel = New Label With {
            .Dock = DockStyle.Top,
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(230, 230, 230),
            .Margin = New Padding(0, 0, 0, 8),
            .Text = title
        }
        card.Controls.Add(titleLabel)

        Dim valueLabel = New Label With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 24.0F, FontStyle.Bold),
            .ForeColor = valueColor,
            .Text = "0",
            .TextAlign = ContentAlignment.MiddleLeft
        }
        card.Controls.Add(valueLabel)
        valueLabel.BringToFront()

        cardValues(key) = valueLabel
        Return card
    End Function

    Private Async Sub AdminOverviewDashboardForm_Load(sender As Object, e As EventArgs)
        cmbRange.Items.AddRange(New Object() {"Today", "This Week", "This Month", "This Year", "Custom"})
        cmbRange.SelectedIndex = 2
        ToggleCustomRangePanel(False)
        isInitialized = True
        Await RefreshDashboardAsync()
    End Sub

    Private Sub UpdateSubtitle()
        If lblSubtitle Is Nothing Then
            Return
        End If

        If _currentUser Is Nothing Then
            lblSubtitle.Text = "Attendance and leave summaries in one glance."
            Return
        End If

        Dim displayName = $"{_currentUser.FirstName} {_currentUser.LastName}".Trim()
        If String.IsNullOrWhiteSpace(displayName) Then
            displayName = _currentUser.Username
        End If

        lblSubtitle.Text = $"Managed by {displayName}"
    End Sub

    Private Async Sub OnRangeChanged(sender As Object, e As EventArgs)
        If Not isInitialized Then
            Return
        End If

        Dim selectedRange = If(TryCast(cmbRange.SelectedItem, String), String.Empty)
        ToggleCustomRangePanel(String.Equals(selectedRange, "Custom", StringComparison.OrdinalIgnoreCase))

        Await RefreshDashboardAsync()
    End Sub

    Private Async Sub OnRefreshClicked(sender As Object, e As EventArgs)
        Await RefreshDashboardAsync()
    End Sub

    Private Async Function RefreshDashboardAsync() As Task
        If isRefreshing Then
            Return
        End If

        Dim rangeLabel = If(TryCast(cmbRange.SelectedItem, String), "This Month")
        Dim bounds = GetRangeBounds(rangeLabel)

        Try
            isRefreshing = True
            ToggleLoadingState(True)

            Dim summary = Await employeeRepository.GetAdminDashboardSummaryAsync(bounds.StartDate, bounds.EndDate)
            UpdateCards(summary)

            Dim employees = Await employeeRepository.GetEmployeesAsync()
            If employees IsNot Nothing Then
                allEmployees = employees
            Else
                allEmployees = New DataTable()
            End If
            employeeBindingSource.DataSource = allEmployees
            ApplyEmployeeSearch()

            lblStatus.ForeColor = Color.FromArgb(24, 44, 76)
            lblStatus.Text = $"Showing {rangeLabel.ToLower()} insights · {bounds.StartDate:dd MMM} – {bounds.EndDate.AddDays(-1):dd MMM}"
            lblUpdated.Text = $"Updated {DateTime.Now:dd MMM yyyy hh:mm tt}"
        Catch ex As Exception
            lblStatus.ForeColor = Color.FromArgb(211, 47, 47)
            lblStatus.Text = $"Unable to refresh dashboard: {ex.Message}"
        Finally
            ToggleLoadingState(False)
            isRefreshing = False
        End Try
    End Function

    Private Sub ToggleLoadingState(isLoading As Boolean)
        cmbRange.Enabled = Not isLoading
        btnRefresh.Enabled = Not isLoading
        btnRefresh.Text = If(isLoading, "Refreshing...", "Refresh")
    End Sub

    Private Sub UpdateCards(summary As AdminDashboardSummary)
        If summary Is Nothing Then
            For Each label In cardValues.Values
                label.Text = "0"
            Next
            Return
        End If

        cardValues("Total").Text = summary.TotalEmployees.ToString("N0")
        cardValues("Present").Text = summary.PresentCount.ToString("N0")
        cardValues("Absent").Text = summary.AbsentCount.ToString("N0")
        cardValues("Pending").Text = summary.PendingLeaves.ToString("N0")
        cardValues("Approved").Text = summary.ApprovedLeaves.ToString("N0")
    End Sub

    Private Sub FormatEmployeeGrid()
        If gridEmployees.Columns.Count = 0 Then
            Return
        End If

        Dim hiddenColumns = New String() {"EmployeeID", "FirstName", "LastName", "Email", "Phone", "Salary", "CreatedDate"}
        For Each columnName In hiddenColumns
            If gridEmployees.Columns.Contains(columnName) Then
                gridEmployees.Columns(columnName).Visible = False
            End If
        Next

        If gridEmployees.Columns.Contains("FullName") Then
            gridEmployees.Columns("FullName").HeaderText = "Employee"
            gridEmployees.Columns("FullName").DisplayIndex = 0
        End If

        If gridEmployees.Columns.Contains("EmployeeCode") Then
            gridEmployees.Columns("EmployeeCode").HeaderText = "Code"
            gridEmployees.Columns("EmployeeCode").DisplayIndex = 1
        End If

        If gridEmployees.Columns.Contains("Department") Then
            gridEmployees.Columns("Department").HeaderText = "Department"
        End If

        If gridEmployees.Columns.Contains("Position") Then
            gridEmployees.Columns("Position").HeaderText = "Role"
        End If

        If gridEmployees.Columns.Contains("IsActive") Then
            gridEmployees.Columns("IsActive").HeaderText = "Active"
        End If
    End Sub

    Private Sub OnSearchTextChanged(sender As Object, e As EventArgs)
        ApplyEmployeeSearch()
    End Sub

    Private Sub ApplyEmployeeSearch()
        If employeeBindingSource Is Nothing Then
            Return
        End If

        If allEmployees Is Nothing OrElse allEmployees.Columns.Count = 0 Then
            employeeBindingSource.DataSource = Nothing
            Return
        End If

        If employeeBindingSource.DataSource IsNot allEmployees Then
            employeeBindingSource.DataSource = allEmployees
        End If

        Dim keyword = If(txtEmployeeSearch?.Text, String.Empty).Trim()

        If String.IsNullOrWhiteSpace(keyword) Then
            employeeBindingSource.RemoveFilter()
        Else
            Dim safeKeyword = keyword.Replace("'", "''")
            Dim searchColumns = New String() {"FullName", "EmployeeCode", "Department", "Position"}
            Dim filters = New List(Of String)()

            For Each column In searchColumns
                If allEmployees.Columns.Contains(column) Then
                    filters.Add($"{column} LIKE '%{safeKeyword}%'")
                End If
            Next

            If filters.Count = 0 Then
                employeeBindingSource.RemoveFilter()
            Else
                employeeBindingSource.Filter = String.Join(" OR ", filters)
            End If
        End If

        FormatEmployeeGrid()
    End Sub

    Private Sub ToggleCustomRangePanel(isVisible As Boolean)
        If customRangePanel Is Nothing Then
            Return
        End If

        customRangePanel.Visible = isVisible
    End Sub

    Private Async Sub OnCustomRangeChanged(sender As Object, e As EventArgs)
        If Not isInitialized Then
            Return
        End If

        If Not String.Equals(TryCast(cmbRange.SelectedItem, String), "Custom", StringComparison.OrdinalIgnoreCase) Then
            Return
        End If

        If dtpRangeFrom IsNot Nothing AndAlso dtpRangeTo IsNot Nothing AndAlso dtpRangeFrom.Value.Date > dtpRangeTo.Value.Date Then
            dtpRangeTo.Value = dtpRangeFrom.Value.Date
        End If

        Await RefreshDashboardAsync()
    End Sub

    Private Function GetRangeBounds(rangeLabel As String) As DateRange
        Dim today = Date.Today

        Select Case rangeLabel
            Case "Today"
                Return New DateRange With {.StartDate = today, .EndDate = today.AddDays(1)}
            Case "This Week"
                Dim currentDayOfWeek = CInt(today.DayOfWeek)
                Dim offset = (currentDayOfWeek - CInt(Global.System.DayOfWeek.Monday) + 7) Mod 7
                Dim startOfWeek = today.AddDays(-offset)
                Return New DateRange With {.StartDate = startOfWeek, .EndDate = startOfWeek.AddDays(7)}
            Case "This Month"
                Dim firstOfMonth = New Date(today.Year, today.Month, 1)
                Return New DateRange With {.StartDate = firstOfMonth, .EndDate = firstOfMonth.AddMonths(1)}
            Case "This Year"
                Dim firstOfYear = New Date(today.Year, 1, 1)
                Return New DateRange With {.StartDate = firstOfYear, .EndDate = firstOfYear.AddYears(1)}
            Case "Custom"
                Dim startDate = If(dtpRangeFrom Is Nothing, today, dtpRangeFrom.Value.Date)
                Dim endDate = If(dtpRangeTo Is Nothing, startDate, dtpRangeTo.Value.Date)
                If endDate < startDate Then
                    endDate = startDate
                End If
                Return New DateRange With {.StartDate = startDate, .EndDate = endDate.AddDays(1)}
            Case Else
                Dim defaultStart = New Date(today.Year, today.Month, 1)
                Return New DateRange With {.StartDate = defaultStart, .EndDate = defaultStart.AddMonths(1)}
        End Select
    End Function
End Class

Public Class AdminSettingsForm
    Inherits Form

    Private ReadOnly passwordControl As PasswordSettingsControl
    Private _currentUser As EmployeeRecord

    Public Sub New()
        DoubleBuffered = True
        BackColor = Color.White
        FormBorderStyle = FormBorderStyle.None
        ControlBox = False

        passwordControl = New PasswordSettingsControl() With {
            .Dock = DockStyle.Fill
        }
        passwordControl.HeaderText = "Security settings"
        passwordControl.DescriptionText = "Change the administrator password to keep approvals protected."
        Controls.Add(passwordControl)
    End Sub

    Public Property CurrentUser As EmployeeRecord
        Get
            Return _currentUser
        End Get
        Set(value As EmployeeRecord)
            _currentUser = value
            passwordControl.CurrentUser = value
        End Set
    End Property
End Class