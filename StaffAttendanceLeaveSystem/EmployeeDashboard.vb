Imports System.ComponentModel
Imports System.Configuration
Imports System.Data
Imports System.Drawing
Imports StaffAttendanceLeaveSystem.DataAccess
Imports StaffAttendanceLeaveSystem.Security

Public Class EmployeeDashboard
    Private ReadOnly employeeRepository As EmployeeRepository
    Private ReadOnly isDesignMode As Boolean
    Private _currentUser As EmployeeRecord
    Private navButtons As List(Of Button)
    Private ReadOnly navDefaultColor As Color = Color.FromArgb(35, 74, 128)
    Private ReadOnly navSelectedColor As Color = Color.FromArgb(55, 94, 148)
    Private ReadOnly successColor As Color = Color.FromArgb(27, 94, 32)
    Private ReadOnly errorColor As Color = Color.FromArgb(211, 47, 47)

    Public Sub New()
        InitializeComponent()

        isDesignMode = LicenseManager.UsageMode = LicenseUsageMode.Designtime
        If Not isDesignMode Then
            employeeRepository = EmployeeRepository.CreateFromConfiguration()
        End If
    End Sub

    Public Property CurrentUser As EmployeeRecord
        Get
            Return _currentUser
        End Get
        Set(value As EmployeeRecord)
            _currentUser = value
            UpdateWelcomeMessage()
            UpdatePasswordSettingsContext()
        End Set
    End Property

    Private Async Sub EmployeeDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        navButtons = New List(Of Button) From {btnDashboard, btnAttendance, btnLeaveRequest, btnNotice, btnSettings}
        UpdateWelcomeMessage()
        UpdateLeaveDurationText()
        UpdatePasswordSettingsContext()

        If isDesignMode Then
            Return
        End If

        Await ShowDashboardAsync()
    End Sub

    Private Sub UpdatePasswordSettingsContext()
        If passwordSettingsControl Is Nothing Then
            Return
        End If

        If String.IsNullOrWhiteSpace(passwordSettingsControl.DescriptionText) Then
            passwordSettingsControl.DescriptionText = "Change your account password. Strong passwords keep your profile secure."
        End If

        passwordSettingsControl.CurrentUser = _currentUser
    End Sub

    Private Sub UpdateWelcomeMessage()
        If lblWelcome Is Nothing Then Return

        Dim displayName As String = "Employee"
        If _currentUser IsNot Nothing Then
            Dim name = $"{_currentUser.FirstName} {_currentUser.LastName}".Trim()
            If Not String.IsNullOrWhiteSpace(name) Then
                displayName = name
            ElseIf Not String.IsNullOrWhiteSpace(_currentUser.Username) Then
                displayName = _currentUser.Username
            End If
        End If

        lblWelcome.Text = $"Welcome, {displayName}"
    End Sub

    Private Sub HighlightMenu(selected As Button)
        If navButtons Is Nothing Then Return

        For Each btn In navButtons
            btn.BackColor = If(btn Is selected, navSelectedColor, navDefaultColor)
        Next
    End Sub

    Private Sub ConfigureSectionVisibility(showCards As Boolean, panelToShow As Panel)
        cardsLayout.Visible = showCards
        sectionContentPanel.Visible = Not showCards

        If showCards Then
            HideAllSectionPanels()
        Else
            HideAllSectionPanels()
            If panelToShow IsNot Nothing Then
                panelToShow.Visible = True
                panelToShow.BringToFront()
            End If
        End If
    End Sub

    Private Sub HideAllSectionPanels()
        attendanceSectionPanel.Visible = False
        leaveSectionPanel.Visible = False
        noticeSectionPanel.Visible = False
        settingsSectionPanel.Visible = False
    End Sub

    Private Async Function ShowDashboardAsync() As Task
        lblActiveSection.Text = "Dashboard"
        lblSectionDescription.Text = "Get an overview of your attendance, leave balance, and notices."
        HighlightMenu(btnDashboard)
        ConfigureSectionVisibility(True, Nothing)

        Await RefreshAttendanceAsync(includeGrid:=False)
        Await RefreshLeaveAsync(includeDetails:=False)
        Await RefreshNoticeAsync(includeList:=False)
    End Function

    Private Async Function ShowAttendanceAsync() As Task
        lblActiveSection.Text = "Attendance Report"
        lblSectionDescription.Text = "Review your daily check-in/out history and attendance trends."
        HighlightMenu(btnAttendance)
        ConfigureSectionVisibility(False, attendanceSectionPanel)

        Await RefreshAttendanceAsync(includeGrid:=True)
    End Function

    Private Async Function ShowLeaveAsync() As Task
        lblActiveSection.Text = "Leave Request"
        lblSectionDescription.Text = "Submit new leave requests and monitor their approval status."
        HighlightMenu(btnLeaveRequest)
        ConfigureSectionVisibility(False, leaveSectionPanel)

        Await RefreshLeaveAsync(includeDetails:=True)
    End Function

    Private Async Function ShowNoticeAsync() As Task
        lblActiveSection.Text = "Notice"
        lblSectionDescription.Text = "Read announcements, warnings, and approvals shared by administrators."
        HighlightMenu(btnNotice)
        ConfigureSectionVisibility(False, noticeSectionPanel)

        Await RefreshNoticeAsync(includeList:=True)
    End Function

    Private Sub ShowSettingsSection()
        lblActiveSection.Text = "Settings"
        lblSectionDescription.Text = "Review your profile information and adjust notification preferences."
        HighlightMenu(btnSettings)
        ConfigureSectionVisibility(False, settingsSectionPanel)
    End Sub

    Private Async Function RefreshAttendanceAsync(includeGrid As Boolean) As Task
        If isDesignMode OrElse employeeRepository Is Nothing OrElse _currentUser Is Nothing Then
            Return
        End If

        Dim records = Await employeeRepository.GetAttendanceAsync(_currentUser.EmployeeID, 60)
        Dim total = records.Rows.Count
        Dim present = 0
        Dim other = 0

        For Each row As DataRow In records.Rows
            Dim status = Convert.ToString(row("Status"))
            If Not String.IsNullOrWhiteSpace(status) AndAlso status.Equals("Present", StringComparison.OrdinalIgnoreCase) Then
                present += 1
            Else
                other += 1
            End If
        Next

        lblAttendanceSummary.Text = $"Records: {total}"
        lblAttendancePresent.Text = $"Present: {present}"
        lblAttendanceAbsent.Text = $"Other: {other}"
        lblAttendanceValue.Text = If(total = 0,
                                    "No attendance records found for the last two months.",
                                    $"Present {present} of {total} recorded days in the last 60 days.")

        If includeGrid Then
            gridAttendance.DataSource = records
            gridAttendance.AutoResizeColumns()
        End If
    End Function

    Private Async Function RefreshLeaveAsync(includeDetails As Boolean) As Task
        If isDesignMode OrElse employeeRepository Is Nothing OrElse _currentUser Is Nothing Then
            Return
        End If

        Dim balances = Await employeeRepository.GetLeaveBalancesAsync(_currentUser.EmployeeID)
        Dim totalRemaining = 0
        For Each row As DataRow In balances.Rows
            totalRemaining += Convert.ToInt32(row("RemainingDays"))
        Next

        Dim summary = If(balances.Rows.Count = 0,
                         "No leave balance has been assigned yet.",
                         $"You have {totalRemaining} leave days remaining for {DateTime.Today.Year}.")
        lblLeaveValue.Text = summary

        If includeDetails Then
            gridLeaveBalance.DataSource = balances
            gridLeaveBalance.AutoResizeColumns()
        End If

        Dim requests = Await employeeRepository.GetLeaveRequestsAsync(_currentUser.EmployeeID, 50)

        If includeDetails Then
            gridLeaveRequests.DataSource = requests
            gridLeaveRequests.AutoResizeColumns()
        Else
            Dim pending = 0
            Dim approved = 0
            For Each row As DataRow In requests.Rows
                Dim status = Convert.ToString(row("Status"))
                If status IsNot Nothing AndAlso status.Equals("Pending", StringComparison.OrdinalIgnoreCase) Then
                    pending += 1
                ElseIf status IsNot Nothing AndAlso status.Equals("Approved", StringComparison.OrdinalIgnoreCase) Then
                    approved += 1
                End If
            Next

            If requests.Rows.Count > 0 Then
                lblLeaveValue.Text &= $" Pending: {pending}, Approved: {approved}."
            End If
        End If

        If includeDetails Then
            Await LoadLeaveTypesAsync()
        End If
    End Function

    Private Async Function RefreshNoticeAsync(includeList As Boolean) As Task
        If isDesignMode OrElse employeeRepository Is Nothing OrElse _currentUser Is Nothing Then
            Return
        End If

        Dim noticeItems As New List(Of KeyValuePair(Of DateTime, String))()

        Dim leaveRequests = Await employeeRepository.GetLeaveRequestsAsync(_currentUser.EmployeeID, 25)
        For Each row As DataRow In leaveRequests.Rows
            Dim created = If(row.IsNull("CreatedDate"), DateTime.Now, Convert.ToDateTime(row("CreatedDate")))
            Dim status = Convert.ToString(row("Status"))
            Dim leaveType = Convert.ToString(row("LeaveTypeName"))
            Dim comment = If(row.IsNull("Comments"), String.Empty, Convert.ToString(row("Comments")))

            Dim message = $"{created:dd MMM} · Leave {status} ({leaveType})"
            If Not String.IsNullOrWhiteSpace(comment) Then
                message &= $" – {comment}"
            End If

            noticeItems.Add(New KeyValuePair(Of DateTime, String)(created, message))
        Next

        Dim attendanceAlerts = Await employeeRepository.GetAttendanceAsync(_currentUser.EmployeeID, 14)
        For Each row As DataRow In attendanceAlerts.Rows
            Dim status = Convert.ToString(row("Status"))
            Dim notes = If(row.IsNull("Notes"), String.Empty, Convert.ToString(row("Notes")))
            Dim needsNotice = Not String.IsNullOrWhiteSpace(notes) OrElse Not String.Equals(status, "Present", StringComparison.OrdinalIgnoreCase)

            If needsNotice Then
                Dim day = If(row.IsNull("AttendanceDate"), DateTime.Today, Convert.ToDateTime(row("AttendanceDate")))
                Dim summary = $"{day:dd MMM} · Attendance {status}"
                If Not String.IsNullOrWhiteSpace(notes) Then
                    summary &= $" – {notes}"
                End If

                noticeItems.Add(New KeyValuePair(Of DateTime, String)(day, summary))
            End If
        Next

        noticeItems.Sort(Function(a, b) b.Key.CompareTo(a.Key))

        If includeList Then
            noticeList.Items.Clear()
            If noticeItems.Count = 0 Then
                noticeList.Items.Add("No notices yet.")
            Else
                Dim limit = Math.Min(noticeItems.Count, 30)
                For i = 0 To limit - 1
                    noticeList.Items.Add(noticeItems(i).Value)
                Next
            End If
        End If

        lblNoticeValue.Text = If(noticeItems.Count = 0,
                                 "No recent notices or approvals.",
                                 $"{noticeItems.Count} updates in the last two weeks.")
    End Function

    Private Async Function LoadLeaveTypesAsync() As Task
        Dim types = Await employeeRepository.GetLeaveTypesAsync()
        cmbLeaveType.DataSource = types
        cmbLeaveType.DisplayMember = "LeaveTypeName"
        cmbLeaveType.ValueMember = "LeaveTypeID"
    End Function

    Private Sub UpdateLeaveDurationText()
        If lblLeaveDuration Is Nothing Then Return

        Dim startDate = dtpLeaveStart.Value.Date
        Dim endDate = dtpLeaveEnd.Value.Date
        If endDate < startDate Then
            lblLeaveDuration.Text = "Total Days: 0"
            Return
        End If

        Dim totalDays = CInt((endDate - startDate).TotalDays) + 1
        lblLeaveDuration.Text = $"Total Days: {Math.Max(totalDays, 1)}"
    End Sub

    Private Async Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        Await ShowDashboardAsync()
    End Sub

    Private Async Sub btnAttendance_Click(sender As Object, e As EventArgs) Handles btnAttendance.Click
        Await ShowAttendanceAsync()
    End Sub

    Private Async Sub btnLeaveRequest_Click(sender As Object, e As EventArgs) Handles btnLeaveRequest.Click
        Await ShowLeaveAsync()
    End Sub

    Private Async Sub btnNotice_Click(sender As Object, e As EventArgs) Handles btnNotice.Click
        Await ShowNoticeAsync()
    End Sub

    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
        ShowSettingsSection()
    End Sub

    Private Sub dtpLeaveStart_ValueChanged(sender As Object, e As EventArgs) Handles dtpLeaveStart.ValueChanged
        If dtpLeaveEnd.Value.Date < dtpLeaveStart.Value.Date Then
            dtpLeaveEnd.Value = dtpLeaveStart.Value
        End If
        UpdateLeaveDurationText()
    End Sub

    Private Sub dtpLeaveEnd_ValueChanged(sender As Object, e As EventArgs) Handles dtpLeaveEnd.ValueChanged
        UpdateLeaveDurationText()
    End Sub

    Private Async Sub btnSubmitLeave_Click(sender As Object, e As EventArgs) Handles btnSubmitLeave.Click
        If isDesignMode OrElse employeeRepository Is Nothing OrElse _currentUser Is Nothing Then
            lblLeaveFormStatus.ForeColor = errorColor
            lblLeaveFormStatus.Text = "Unable to submit: missing employee context."
            Return
        End If

        If cmbLeaveType.SelectedValue Is Nothing Then
            lblLeaveFormStatus.ForeColor = errorColor
            lblLeaveFormStatus.Text = "Please select a leave type."
            cmbLeaveType.Focus()
            Return
        End If

        Dim startDate = dtpLeaveStart.Value.Date
        Dim endDate = dtpLeaveEnd.Value.Date
        If endDate < startDate Then
            lblLeaveFormStatus.ForeColor = errorColor
            lblLeaveFormStatus.Text = "End date cannot be earlier than start date."
            dtpLeaveEnd.Focus()
            Return
        End If

        Dim reason = txtLeaveReason.Text.Trim()
        If String.IsNullOrWhiteSpace(reason) Then
            lblLeaveFormStatus.ForeColor = errorColor
            lblLeaveFormStatus.Text = "Please provide a reason for the leave request."
            txtLeaveReason.Focus()
            Return
        End If

        Dim totalDays = CInt((endDate - startDate).TotalDays) + 1
        If totalDays <= 0 Then totalDays = 1

        btnSubmitLeave.Enabled = False
        lblLeaveFormStatus.ForeColor = navDefaultColor
        lblLeaveFormStatus.Text = "Submitting leave request..."

        Try
            Dim leaveTypeId = Convert.ToInt32(cmbLeaveType.SelectedValue)
            Await employeeRepository.SubmitLeaveRequestAsync(_currentUser.EmployeeID, leaveTypeId, startDate, endDate, totalDays, reason)

            lblLeaveFormStatus.ForeColor = successColor
            lblLeaveFormStatus.Text = "Leave request submitted and pending approval."
            txtLeaveReason.Clear()
            UpdateLeaveDurationText()

            Await RefreshLeaveAsync(includeDetails:=True)
            Await RefreshNoticeAsync(includeList:=True)
        Catch ex As Exception
            lblLeaveFormStatus.ForeColor = errorColor
            lblLeaveFormStatus.Text = $"Unable to submit request: {ex.Message}"
        Finally
            btnSubmitLeave.Enabled = True
        End Try
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Close()
    End Sub
End Class

Public Class PasswordSettingsControl
    Inherits UserControl

    Private ReadOnly successColor As Color = Color.FromArgb(27, 94, 32)
    Private ReadOnly errorColor As Color = Color.FromArgb(211, 47, 47)
    Private ReadOnly neutralColor As Color = Color.FromArgb(24, 44, 76)

    Private layoutRoot As TableLayoutPanel
    Private lblHeader As Label
    Private lblDescription As Label
    Private lblUserInfo As Label
    Private txtCurrentPassword As TextBox
    Private txtNewPassword As TextBox
    Private txtConfirmPassword As TextBox
    Private btnUpdatePassword As Button
    Private lblStatus As Label

    Private employeeRepository As EmployeeRepository
    Private passwordHelper As JwtPasswordHelper
    Private _currentUser As EmployeeRecord

    Public Sub New()
        DoubleBuffered = True
        BackColor = Color.White
        BuildLayout()
    End Sub

    Public Property HeaderText As String
        Get
            Return lblHeader.Text
        End Get
        Set(value As String)
            lblHeader.Text = value
        End Set
    End Property

    Public Property DescriptionText As String
        Get
            Return lblDescription.Text
        End Get
        Set(value As String)
            lblDescription.Text = value
        End Set
    End Property

    Public Property CurrentUser As EmployeeRecord
        Get
            Return _currentUser
        End Get
        Set(value As EmployeeRecord)
            _currentUser = value
            UpdateUserInfo()
        End Set
    End Property

    Private Sub BuildLayout()
        layoutRoot = New TableLayoutPanel With {
            .ColumnCount = 1,
            .Dock = DockStyle.Fill,
            .AutoSize = False,
            .RowCount = 5
        }
        layoutRoot.RowStyles.Add(New RowStyle())
        layoutRoot.RowStyles.Add(New RowStyle())
        layoutRoot.RowStyles.Add(New RowStyle())
        layoutRoot.RowStyles.Add(New RowStyle())
        layoutRoot.RowStyles.Add(New RowStyle())

        lblHeader = New Label With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Times New Roman", 16.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(24, 44, 76),
            .Margin = New Padding(0, 0, 0, 5),
            .Text = "Password settings"
        }
        layoutRoot.Controls.Add(lblHeader, 0, 0)

        lblDescription = New Label With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(95, 95, 95),
            .Margin = New Padding(0, 0, 0, 8),
            .Text = "Update the password that secures your account."
        }
        layoutRoot.Controls.Add(lblDescription, 0, 1)

        lblUserInfo = New Label With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(45, 45, 45),
            .Margin = New Padding(0, 0, 0, 10)
        }
        layoutRoot.Controls.Add(lblUserInfo, 0, 2)

        Dim formLayout = New TableLayoutPanel With {
            .ColumnCount = 2,
            .Dock = DockStyle.Top,
            .AutoSize = True
        }
        formLayout.ColumnStyles.Add(New ColumnStyle())
        formLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        layoutRoot.Controls.Add(formLayout, 0, 3)

        formLayout.Controls.Add(CreateFieldLabel("Current password"), 0, 0)
        txtCurrentPassword = CreatePasswordTextBox()
        formLayout.Controls.Add(txtCurrentPassword, 1, 0)

        formLayout.Controls.Add(CreateFieldLabel("New password"), 0, 1)
        txtNewPassword = CreatePasswordTextBox()
        formLayout.Controls.Add(txtNewPassword, 1, 1)

        formLayout.Controls.Add(CreateFieldLabel("Confirm password"), 0, 2)
        txtConfirmPassword = CreatePasswordTextBox()
        formLayout.Controls.Add(txtConfirmPassword, 1, 2)

        btnUpdatePassword = New Button With {
            .Text = "Update password",
            .BackColor = Color.FromArgb(35, 74, 128),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Width = 180,
            .Height = 36,
            .Margin = New Padding(0, 15, 0, 0)
        }
        btnUpdatePassword.FlatAppearance.BorderSize = 0
        AddHandler btnUpdatePassword.Click, AddressOf OnUpdatePasswordClick
        formLayout.Controls.Add(btnUpdatePassword, 1, 3)

        lblStatus = New Label With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(95, 95, 95),
            .Margin = New Padding(0, 15, 0, 0)
        }
        layoutRoot.Controls.Add(lblStatus, 0, 4)

        Controls.Add(layoutRoot)
        UpdateUserInfo()
    End Sub

    Private Shared Function CreateFieldLabel(text As String) As Label
        Return New Label With {
            .Text = text,
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Margin = New Padding(0, 0, 12, 10),
            .TextAlign = ContentAlignment.MiddleLeft
        }
    End Function

    Private Shared Function CreatePasswordTextBox() As TextBox
        Return New TextBox With {
            .Dock = DockStyle.Fill,
            .UseSystemPasswordChar = True,
            .MaxLength = 100
        }
    End Function

    Private Sub UpdateUserInfo()
        If lblUserInfo Is Nothing Then
            Return
        End If

        If _currentUser Is Nothing Then
            lblUserInfo.Text = "No active account detected."
            Return
        End If

        Dim displayName = $"{_currentUser.FirstName} {_currentUser.LastName}".Trim()
        If String.IsNullOrWhiteSpace(displayName) Then
            displayName = _currentUser.Username
        End If

        lblUserInfo.Text = $"Signed in as {displayName}"
    End Sub

    Private Sub EnsureDependencies()
        If employeeRepository Is Nothing Then
            employeeRepository = EmployeeRepository.CreateFromConfiguration()
        End If

        If passwordHelper Is Nothing Then
            Dim secret = ConfigurationManager.AppSettings("JwtSecret")
            If String.IsNullOrWhiteSpace(secret) Then
                Throw New ConfigurationErrorsException("AppSetting 'JwtSecret' is missing or empty.")
            End If

            passwordHelper = New JwtPasswordHelper(secret)
        End If
    End Sub

    Private Sub ShowStatus(message As String, color As Color)
        lblStatus.ForeColor = color
        lblStatus.Text = message
    End Sub

    Private Function ValidateInput(currentPassword As String, newPassword As String, confirmPassword As String) As Boolean
        If _currentUser Is Nothing Then
            ShowStatus("No active user context found.", errorColor)
            Return False
        End If

        If String.IsNullOrWhiteSpace(currentPassword) OrElse String.IsNullOrWhiteSpace(newPassword) OrElse String.IsNullOrWhiteSpace(confirmPassword) Then
            ShowStatus("All password fields are required.", errorColor)
            Return False
        End If

        If newPassword.Length < 6 Then
            ShowStatus("Use at least 6 characters for the new password.", errorColor)
            Return False
        End If

        If String.Equals(currentPassword, newPassword, StringComparison.Ordinal) Then
            ShowStatus("New password must differ from the current password.", errorColor)
            Return False
        End If

        If Not String.Equals(newPassword, confirmPassword, StringComparison.Ordinal) Then
            ShowStatus("New password and confirmation do not match.", errorColor)
            Return False
        End If

        Return True
    End Function

    Private Async Sub OnUpdatePasswordClick(sender As Object, e As EventArgs)
        Dim currentPassword = txtCurrentPassword.Text
        Dim newPassword = txtNewPassword.Text
        Dim confirmPassword = txtConfirmPassword.Text

        Try
            EnsureDependencies()
        Catch ex As Exception
            ShowStatus($"Configuration error: {ex.Message}", errorColor)
            Return
        End Try

        If Not ValidateInput(currentPassword, newPassword, confirmPassword) Then
            Return
        End If

        If String.IsNullOrWhiteSpace(_currentUser.PasswordToken) Then
            ShowStatus("Existing password token is not available.", errorColor)
            Return
        End If

        If Not passwordHelper.VerifyPassword(currentPassword, _currentUser.PasswordToken) Then
            ShowStatus("Current password is incorrect.", errorColor)
            txtCurrentPassword.SelectAll()
            txtCurrentPassword.Focus()
            Return
        End If

        btnUpdatePassword.Enabled = False
        ShowStatus("Updating password...", neutralColor)

        Try
            Dim newToken = passwordHelper.CreatePasswordToken(newPassword)
            Await employeeRepository.UpdatePasswordAsync(_currentUser.EmployeeID, newToken)

            _currentUser.PasswordToken = newToken
            txtCurrentPassword.Clear()
            txtNewPassword.Clear()
            txtConfirmPassword.Clear()
            ShowStatus("Password updated successfully.", successColor)
        Catch ex As Exception
            ShowStatus($"Unable to update password: {ex.Message}", errorColor)
        Finally
            btnUpdatePassword.Enabled = True
        End Try
    End Sub
End Class
