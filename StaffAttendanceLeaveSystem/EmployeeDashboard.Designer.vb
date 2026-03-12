<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class EmployeeDashboard
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.layoutRoot = New System.Windows.Forms.TableLayoutPanel()
        Me.navPanel = New System.Windows.Forms.Panel()
        Me.navLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.lblMenuTitle = New System.Windows.Forms.Label()
        Me.btnDashboard = New System.Windows.Forms.Button()
        Me.btnAttendance = New System.Windows.Forms.Button()
        Me.btnLeaveRequest = New System.Windows.Forms.Button()
        Me.btnNotice = New System.Windows.Forms.Button()
        Me.btnSettings = New System.Windows.Forms.Button()
        Me.navSpacer = New System.Windows.Forms.Panel()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.contentLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.headerPanel = New System.Windows.Forms.Panel()
        Me.lblSubHeader = New System.Windows.Forms.Label()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.contentPanel = New System.Windows.Forms.Panel()
        Me.contentInnerLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.lblActiveSection = New System.Windows.Forms.Label()
        Me.lblSectionDescription = New System.Windows.Forms.Label()
        Me.cardsLayout = New System.Windows.Forms.FlowLayoutPanel()
        Me.cardAttendance = New System.Windows.Forms.Panel()
        Me.lblAttendanceValue = New System.Windows.Forms.Label()
        Me.lblAttendanceTitle = New System.Windows.Forms.Label()
        Me.cardLeave = New System.Windows.Forms.Panel()
        Me.lblLeaveValue = New System.Windows.Forms.Label()
        Me.lblLeaveTitle = New System.Windows.Forms.Label()
        Me.cardNotice = New System.Windows.Forms.Panel()
        Me.lblNoticeValue = New System.Windows.Forms.Label()
        Me.lblNoticeTitle = New System.Windows.Forms.Label()
        Me.sectionContentPanel = New System.Windows.Forms.Panel()
        Me.settingsSectionPanel = New System.Windows.Forms.Panel()
        Me.passwordSettingsControl = New StaffAttendanceLeaveSystem.PasswordSettingsControl()
        Me.noticeSectionPanel = New System.Windows.Forms.Panel()
        Me.noticeList = New System.Windows.Forms.ListBox()
        Me.lblNoticeHint = New System.Windows.Forms.Label()
        Me.leaveSectionPanel = New System.Windows.Forms.Panel()
        Me.leaveLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.leaveBalanceGroup = New System.Windows.Forms.GroupBox()
        Me.gridLeaveBalance = New System.Windows.Forms.DataGridView()
        Me.leaveRequestsGroup = New System.Windows.Forms.GroupBox()
        Me.gridLeaveRequests = New System.Windows.Forms.DataGridView()
        Me.leaveFormPanel = New System.Windows.Forms.Panel()
        Me.leaveFormLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.lblLeaveType = New System.Windows.Forms.Label()
        Me.cmbLeaveType = New System.Windows.Forms.ComboBox()
        Me.lblLeaveStart = New System.Windows.Forms.Label()
        Me.dtpLeaveStart = New System.Windows.Forms.DateTimePicker()
        Me.lblLeaveEnd = New System.Windows.Forms.Label()
        Me.dtpLeaveEnd = New System.Windows.Forms.DateTimePicker()
        Me.lblLeaveReason = New System.Windows.Forms.Label()
        Me.txtLeaveReason = New System.Windows.Forms.TextBox()
        Me.lblLeaveDuration = New System.Windows.Forms.Label()
        Me.btnSubmitLeave = New System.Windows.Forms.Button()
        Me.lblLeaveFormStatus = New System.Windows.Forms.Label()
        Me.attendanceSectionPanel = New System.Windows.Forms.Panel()
        Me.gridAttendance = New System.Windows.Forms.DataGridView()
        Me.attendanceSummaryPanel = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblAttendanceSummary = New System.Windows.Forms.Label()
        Me.lblAttendancePresent = New System.Windows.Forms.Label()
        Me.lblAttendanceAbsent = New System.Windows.Forms.Label()
        Me.layoutRoot.SuspendLayout()
        Me.navPanel.SuspendLayout()
        Me.navLayout.SuspendLayout()
        Me.contentLayout.SuspendLayout()
        Me.headerPanel.SuspendLayout()
        Me.contentPanel.SuspendLayout()
        Me.contentInnerLayout.SuspendLayout()
        Me.cardsLayout.SuspendLayout()
        Me.cardAttendance.SuspendLayout()
        Me.cardLeave.SuspendLayout()
        Me.cardNotice.SuspendLayout()
        Me.sectionContentPanel.SuspendLayout()
        Me.settingsSectionPanel.SuspendLayout()
        Me.noticeSectionPanel.SuspendLayout()
        Me.leaveSectionPanel.SuspendLayout()
        Me.leaveLayout.SuspendLayout()
        Me.leaveBalanceGroup.SuspendLayout()
        CType(Me.gridLeaveBalance, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.leaveRequestsGroup.SuspendLayout()
        CType(Me.gridLeaveRequests, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.leaveFormPanel.SuspendLayout()
        Me.leaveFormLayout.SuspendLayout()
        Me.attendanceSectionPanel.SuspendLayout()
        CType(Me.gridAttendance, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.attendanceSummaryPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'layoutRoot
        '
        Me.layoutRoot.ColumnCount = 2
        Me.layoutRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 260.0!))
        Me.layoutRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.layoutRoot.Controls.Add(Me.navPanel, 0, 0)
        Me.layoutRoot.Controls.Add(Me.contentLayout, 1, 0)
        Me.layoutRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.layoutRoot.Location = New System.Drawing.Point(0, 0)
        Me.layoutRoot.Name = "layoutRoot"
        Me.layoutRoot.RowCount = 1
        Me.layoutRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.layoutRoot.Size = New System.Drawing.Size(1184, 681)
        Me.layoutRoot.TabIndex = 0
        '
        'navPanel
        '
        Me.navPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.navPanel.Controls.Add(Me.navLayout)
        Me.navPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.navPanel.Location = New System.Drawing.Point(0, 0)
        Me.navPanel.Margin = New System.Windows.Forms.Padding(0)
        Me.navPanel.Name = "navPanel"
        Me.navPanel.Padding = New System.Windows.Forms.Padding(18, 30, 18, 30)
        Me.navPanel.Size = New System.Drawing.Size(260, 681)
        Me.navPanel.TabIndex = 0
        '
        'navLayout
        '
        Me.navLayout.ColumnCount = 1
        Me.navLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.navLayout.Controls.Add(Me.lblMenuTitle, 0, 0)
        Me.navLayout.Controls.Add(Me.btnDashboard, 0, 1)
        Me.navLayout.Controls.Add(Me.btnAttendance, 0, 2)
        Me.navLayout.Controls.Add(Me.btnLeaveRequest, 0, 3)
        Me.navLayout.Controls.Add(Me.btnNotice, 0, 4)
        Me.navLayout.Controls.Add(Me.btnSettings, 0, 5)
        Me.navLayout.Controls.Add(Me.navSpacer, 0, 6)
        Me.navLayout.Controls.Add(Me.btnLogout, 0, 7)
        Me.navLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.navLayout.Location = New System.Drawing.Point(18, 30)
        Me.navLayout.Name = "navLayout"
        Me.navLayout.RowCount = 8
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.navLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.navLayout.Size = New System.Drawing.Size(224, 621)
        Me.navLayout.TabIndex = 0
        '
        'lblMenuTitle
        '
        Me.lblMenuTitle.AutoSize = True
        Me.lblMenuTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblMenuTitle.Font = New System.Drawing.Font("Times New Roman", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblMenuTitle.ForeColor = System.Drawing.Color.White
        Me.lblMenuTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblMenuTitle.Margin = New System.Windows.Forms.Padding(0, 0, 0, 20)
        Me.lblMenuTitle.Name = "lblMenuTitle"
        Me.lblMenuTitle.Size = New System.Drawing.Size(224, 82)
        Me.lblMenuTitle.TabIndex = 0
        Me.lblMenuTitle.Text = "Employee Menu"
        '
        'btnDashboard
        '
        Me.btnDashboard.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDashboard.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnDashboard.ForeColor = System.Drawing.Color.White
        Me.btnDashboard.Location = New System.Drawing.Point(0, 102)
        Me.btnDashboard.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.btnDashboard.MinimumSize = New System.Drawing.Size(0, 48)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnDashboard.Size = New System.Drawing.Size(224, 50)
        Me.btnDashboard.TabIndex = 1
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDashboard.UseVisualStyleBackColor = False
        '
        'btnAttendance
        '
        Me.btnAttendance.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnAttendance.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAttendance.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnAttendance.FlatAppearance.BorderSize = 0
        Me.btnAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAttendance.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnAttendance.ForeColor = System.Drawing.Color.White
        Me.btnAttendance.Location = New System.Drawing.Point(0, 162)
        Me.btnAttendance.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.btnAttendance.MinimumSize = New System.Drawing.Size(0, 48)
        Me.btnAttendance.Name = "btnAttendance"
        Me.btnAttendance.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnAttendance.Size = New System.Drawing.Size(224, 50)
        Me.btnAttendance.TabIndex = 2
        Me.btnAttendance.Text = "Attendance Report"
        Me.btnAttendance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAttendance.UseVisualStyleBackColor = False
        '
        'btnLeaveRequest
        '
        Me.btnLeaveRequest.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnLeaveRequest.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLeaveRequest.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnLeaveRequest.FlatAppearance.BorderSize = 0
        Me.btnLeaveRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLeaveRequest.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnLeaveRequest.ForeColor = System.Drawing.Color.White
        Me.btnLeaveRequest.Location = New System.Drawing.Point(0, 222)
        Me.btnLeaveRequest.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.btnLeaveRequest.MinimumSize = New System.Drawing.Size(0, 48)
        Me.btnLeaveRequest.Name = "btnLeaveRequest"
        Me.btnLeaveRequest.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnLeaveRequest.Size = New System.Drawing.Size(224, 50)
        Me.btnLeaveRequest.TabIndex = 3
        Me.btnLeaveRequest.Text = "Leave Request"
        Me.btnLeaveRequest.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLeaveRequest.UseVisualStyleBackColor = False
        '
        'btnNotice
        '
        Me.btnNotice.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnNotice.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNotice.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnNotice.FlatAppearance.BorderSize = 0
        Me.btnNotice.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNotice.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnNotice.ForeColor = System.Drawing.Color.White
        Me.btnNotice.Location = New System.Drawing.Point(0, 282)
        Me.btnNotice.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.btnNotice.MinimumSize = New System.Drawing.Size(0, 48)
        Me.btnNotice.Name = "btnNotice"
        Me.btnNotice.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnNotice.Size = New System.Drawing.Size(224, 50)
        Me.btnNotice.TabIndex = 4
        Me.btnNotice.Text = "Notice"
        Me.btnNotice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNotice.UseVisualStyleBackColor = False
        '
        'btnSettings
        '
        Me.btnSettings.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSettings.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnSettings.FlatAppearance.BorderSize = 0
        Me.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSettings.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSettings.ForeColor = System.Drawing.Color.White
        Me.btnSettings.Location = New System.Drawing.Point(0, 342)
        Me.btnSettings.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.btnSettings.MinimumSize = New System.Drawing.Size(0, 48)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnSettings.Size = New System.Drawing.Size(224, 50)
        Me.btnSettings.TabIndex = 5
        Me.btnSettings.Text = "Settings"
        Me.btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSettings.UseVisualStyleBackColor = False
        '
        'navSpacer
        '
        Me.navSpacer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.navSpacer.Location = New System.Drawing.Point(0, 402)
        Me.navSpacer.Margin = New System.Windows.Forms.Padding(0)
        Me.navSpacer.Name = "navSpacer"
        Me.navSpacer.Size = New System.Drawing.Size(224, 164)
        Me.navSpacer.TabIndex = 7
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(211, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(47, Byte), Integer))
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Location = New System.Drawing.Point(0, 566)
        Me.btnLogout.Margin = New System.Windows.Forms.Padding(0)
        Me.btnLogout.MinimumSize = New System.Drawing.Size(0, 48)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnLogout.Size = New System.Drawing.Size(224, 55)
        Me.btnLogout.TabIndex = 6
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'contentLayout
        '
        Me.contentLayout.ColumnCount = 1
        Me.contentLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.contentLayout.Controls.Add(Me.headerPanel, 0, 0)
        Me.contentLayout.Controls.Add(Me.contentPanel, 0, 1)
        Me.contentLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.contentLayout.Location = New System.Drawing.Point(260, 0)
        Me.contentLayout.Margin = New System.Windows.Forms.Padding(0)
        Me.contentLayout.Name = "contentLayout"
        Me.contentLayout.RowCount = 2
        Me.contentLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.contentLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.contentLayout.Size = New System.Drawing.Size(924, 681)
        Me.contentLayout.TabIndex = 1
        '
        'headerPanel
        '
        Me.headerPanel.BackColor = System.Drawing.Color.White
        Me.headerPanel.Controls.Add(Me.lblSubHeader)
        Me.headerPanel.Controls.Add(Me.lblWelcome)
        Me.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.headerPanel.Location = New System.Drawing.Point(20, 20)
        Me.headerPanel.Margin = New System.Windows.Forms.Padding(20, 20, 20, 10)
        Me.headerPanel.Name = "headerPanel"
        Me.headerPanel.Padding = New System.Windows.Forms.Padding(30, 25, 30, 25)
        Me.headerPanel.Size = New System.Drawing.Size(884, 120)
        Me.headerPanel.TabIndex = 0
        '
        'lblSubHeader
        '
        Me.lblSubHeader.AutoSize = True
        Me.lblSubHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblSubHeader.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(95, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblSubHeader.Location = New System.Drawing.Point(30, 70)
        Me.lblSubHeader.Margin = New System.Windows.Forms.Padding(0)
        Me.lblSubHeader.Name = "lblSubHeader"
        Me.lblSubHeader.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
        Me.lblSubHeader.Size = New System.Drawing.Size(447, 36)
        Me.lblSubHeader.TabIndex = 1
        Me.lblSubHeader.Text = "Review attendance, leave requests, and notices."
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblWelcome.Font = New System.Drawing.Font("Times New Roman", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.lblWelcome.Location = New System.Drawing.Point(30, 25)
        Me.lblWelcome.Margin = New System.Windows.Forms.Padding(0)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(364, 45)
        Me.lblWelcome.TabIndex = 0
        Me.lblWelcome.Text = "Welcome, Employee"
        '
        'contentPanel
        '
        Me.contentPanel.BackColor = System.Drawing.Color.White
        Me.contentPanel.Controls.Add(Me.contentInnerLayout)
        Me.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.contentPanel.Location = New System.Drawing.Point(20, 160)
        Me.contentPanel.Margin = New System.Windows.Forms.Padding(20, 10, 20, 20)
        Me.contentPanel.Name = "contentPanel"
        Me.contentPanel.Padding = New System.Windows.Forms.Padding(30)
        Me.contentPanel.Size = New System.Drawing.Size(884, 501)
        Me.contentPanel.TabIndex = 1
        '
        'contentInnerLayout
        '
        Me.contentInnerLayout.ColumnCount = 1
        Me.contentInnerLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.contentInnerLayout.Controls.Add(Me.lblActiveSection, 0, 0)
        Me.contentInnerLayout.Controls.Add(Me.lblSectionDescription, 0, 1)
        Me.contentInnerLayout.Controls.Add(Me.cardsLayout, 0, 2)
        Me.contentInnerLayout.Controls.Add(Me.sectionContentPanel, 0, 3)
        Me.contentInnerLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.contentInnerLayout.Location = New System.Drawing.Point(30, 30)
        Me.contentInnerLayout.Name = "contentInnerLayout"
        Me.contentInnerLayout.RowCount = 4
        Me.contentInnerLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.contentInnerLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.contentInnerLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.contentInnerLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.contentInnerLayout.Size = New System.Drawing.Size(824, 441)
        Me.contentInnerLayout.TabIndex = 0
        '
        'lblActiveSection
        '
        Me.lblActiveSection.AutoSize = True
        Me.lblActiveSection.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblActiveSection.Font = New System.Drawing.Font("Times New Roman", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblActiveSection.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.lblActiveSection.Location = New System.Drawing.Point(0, 0)
        Me.lblActiveSection.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.lblActiveSection.Name = "lblActiveSection"
        Me.lblActiveSection.Size = New System.Drawing.Size(824, 36)
        Me.lblActiveSection.TabIndex = 0
        Me.lblActiveSection.Text = "Dashboard"
        '
        'lblSectionDescription
        '
        Me.lblSectionDescription.AutoSize = True
        Me.lblSectionDescription.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSectionDescription.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblSectionDescription.ForeColor = System.Drawing.Color.FromArgb(CType(CType(95, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblSectionDescription.Location = New System.Drawing.Point(0, 46)
        Me.lblSectionDescription.Margin = New System.Windows.Forms.Padding(0, 0, 0, 15)
        Me.lblSectionDescription.Name = "lblSectionDescription"
        Me.lblSectionDescription.Size = New System.Drawing.Size(824, 25)
        Me.lblSectionDescription.TabIndex = 1
        Me.lblSectionDescription.Text = "Get an overview of your attendance, leave balance, and notices."
        '
        'cardsLayout
        '
        Me.cardsLayout.AutoScroll = True
        Me.cardsLayout.Controls.Add(Me.cardAttendance)
        Me.cardsLayout.Controls.Add(Me.cardLeave)
        Me.cardsLayout.Controls.Add(Me.cardNotice)
        Me.cardsLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cardsLayout.Location = New System.Drawing.Point(0, 86)
        Me.cardsLayout.Margin = New System.Windows.Forms.Padding(0)
        Me.cardsLayout.Name = "cardsLayout"
        Me.cardsLayout.Padding = New System.Windows.Forms.Padding(0, 0, 0, 20)
        Me.cardsLayout.Size = New System.Drawing.Size(824, 150)
        Me.cardsLayout.TabIndex = 2
        '
        'cardAttendance
        '
        Me.cardAttendance.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cardAttendance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cardAttendance.Controls.Add(Me.lblAttendanceValue)
        Me.cardAttendance.Controls.Add(Me.lblAttendanceTitle)
        Me.cardAttendance.Location = New System.Drawing.Point(0, 0)
        Me.cardAttendance.Margin = New System.Windows.Forms.Padding(0, 0, 20, 20)
        Me.cardAttendance.Name = "cardAttendance"
        Me.cardAttendance.Padding = New System.Windows.Forms.Padding(15)
        Me.cardAttendance.Size = New System.Drawing.Size(250, 150)
        Me.cardAttendance.TabIndex = 0
        '
        'lblAttendanceValue
        '
        Me.lblAttendanceValue.AutoSize = True
        Me.lblAttendanceValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblAttendanceValue.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAttendanceValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(95, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblAttendanceValue.Location = New System.Drawing.Point(15, 41)
        Me.lblAttendanceValue.Name = "lblAttendanceValue"
        Me.lblAttendanceValue.Size = New System.Drawing.Size(355, 25)
        Me.lblAttendanceValue.TabIndex = 1
        Me.lblAttendanceValue.Text = "Latest attendance details will appear here."
        '
        'lblAttendanceTitle
        '
        Me.lblAttendanceTitle.AutoSize = True
        Me.lblAttendanceTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblAttendanceTitle.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblAttendanceTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.lblAttendanceTitle.Location = New System.Drawing.Point(15, 15)
        Me.lblAttendanceTitle.Margin = New System.Windows.Forms.Padding(0, 0, 0, 5)
        Me.lblAttendanceTitle.Name = "lblAttendanceTitle"
        Me.lblAttendanceTitle.Size = New System.Drawing.Size(228, 26)
        Me.lblAttendanceTitle.TabIndex = 0
        Me.lblAttendanceTitle.Text = "Attendance Snapshot"
        '
        'cardLeave
        '
        Me.cardLeave.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cardLeave.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cardLeave.Controls.Add(Me.lblLeaveValue)
        Me.cardLeave.Controls.Add(Me.lblLeaveTitle)
        Me.cardLeave.Location = New System.Drawing.Point(270, 0)
        Me.cardLeave.Margin = New System.Windows.Forms.Padding(0, 0, 20, 20)
        Me.cardLeave.Name = "cardLeave"
        Me.cardLeave.Padding = New System.Windows.Forms.Padding(15)
        Me.cardLeave.Size = New System.Drawing.Size(250, 150)
        Me.cardLeave.TabIndex = 1
        '
        'lblLeaveValue
        '
        Me.lblLeaveValue.AutoSize = True
        Me.lblLeaveValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLeaveValue.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblLeaveValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(95, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblLeaveValue.Location = New System.Drawing.Point(15, 41)
        Me.lblLeaveValue.Name = "lblLeaveValue"
        Me.lblLeaveValue.Size = New System.Drawing.Size(442, 25)
        Me.lblLeaveValue.TabIndex = 1
        Me.lblLeaveValue.Text = "Submit new leave requests and track responses here."
        '
        'lblLeaveTitle
        '
        Me.lblLeaveTitle.AutoSize = True
        Me.lblLeaveTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblLeaveTitle.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblLeaveTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.lblLeaveTitle.Location = New System.Drawing.Point(15, 15)
        Me.lblLeaveTitle.Margin = New System.Windows.Forms.Padding(0, 0, 0, 5)
        Me.lblLeaveTitle.Name = "lblLeaveTitle"
        Me.lblLeaveTitle.Size = New System.Drawing.Size(213, 26)
        Me.lblLeaveTitle.TabIndex = 0
        Me.lblLeaveTitle.Text = "Leave Management"
        '
        'cardNotice
        '
        Me.cardNotice.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.cardNotice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cardNotice.Controls.Add(Me.lblNoticeValue)
        Me.cardNotice.Controls.Add(Me.lblNoticeTitle)
        Me.cardNotice.Location = New System.Drawing.Point(540, 0)
        Me.cardNotice.Margin = New System.Windows.Forms.Padding(0, 0, 20, 20)
        Me.cardNotice.Name = "cardNotice"
        Me.cardNotice.Padding = New System.Windows.Forms.Padding(15)
        Me.cardNotice.Size = New System.Drawing.Size(250, 150)
        Me.cardNotice.TabIndex = 2
        '
        'lblNoticeValue
        '
        Me.lblNoticeValue.AutoSize = True
        Me.lblNoticeValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNoticeValue.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblNoticeValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(95, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblNoticeValue.Location = New System.Drawing.Point(15, 41)
        Me.lblNoticeValue.Name = "lblNoticeValue"
        Me.lblNoticeValue.Size = New System.Drawing.Size(509, 25)
        Me.lblNoticeValue.TabIndex = 1
        Me.lblNoticeValue.Text = "Important updates from HR or your manager will show here."
        '
        'lblNoticeTitle
        '
        Me.lblNoticeTitle.AutoSize = True
        Me.lblNoticeTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblNoticeTitle.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblNoticeTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.lblNoticeTitle.Location = New System.Drawing.Point(15, 15)
        Me.lblNoticeTitle.Margin = New System.Windows.Forms.Padding(0, 0, 0, 5)
        Me.lblNoticeTitle.Name = "lblNoticeTitle"
        Me.lblNoticeTitle.Size = New System.Drawing.Size(87, 26)
        Me.lblNoticeTitle.TabIndex = 0
        Me.lblNoticeTitle.Text = "Notices"
        '
        'sectionContentPanel
        '
        Me.sectionContentPanel.BackColor = System.Drawing.Color.White
        Me.sectionContentPanel.Controls.Add(Me.settingsSectionPanel)
        Me.sectionContentPanel.Controls.Add(Me.noticeSectionPanel)
        Me.sectionContentPanel.Controls.Add(Me.leaveSectionPanel)
        Me.sectionContentPanel.Controls.Add(Me.attendanceSectionPanel)
        Me.sectionContentPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.sectionContentPanel.Location = New System.Drawing.Point(0, 236)
        Me.sectionContentPanel.Margin = New System.Windows.Forms.Padding(0)
        Me.sectionContentPanel.Name = "sectionContentPanel"
        Me.sectionContentPanel.Size = New System.Drawing.Size(824, 205)
        Me.sectionContentPanel.TabIndex = 3
        Me.sectionContentPanel.Visible = False
        '
        'settingsSectionPanel
        '
        Me.settingsSectionPanel.Controls.Add(Me.passwordSettingsControl)
        Me.settingsSectionPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.settingsSectionPanel.Location = New System.Drawing.Point(0, 0)
        Me.settingsSectionPanel.Name = "settingsSectionPanel"
        Me.settingsSectionPanel.Padding = New System.Windows.Forms.Padding(10)
        Me.settingsSectionPanel.Size = New System.Drawing.Size(824, 205)
        Me.settingsSectionPanel.TabIndex = 3
        Me.settingsSectionPanel.Visible = False
        '
        'passwordSettingsControl
        '
        Me.passwordSettingsControl.BackColor = System.Drawing.Color.White
        Me.passwordSettingsControl.DescriptionText = ""
        Me.passwordSettingsControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.passwordSettingsControl.HeaderText = "Password Settings"
        Me.passwordSettingsControl.Location = New System.Drawing.Point(10, 10)
        Me.passwordSettingsControl.Margin = New System.Windows.Forms.Padding(0)
        Me.passwordSettingsControl.Name = "passwordSettingsControl"
        Me.passwordSettingsControl.Size = New System.Drawing.Size(804, 185)
        Me.passwordSettingsControl.TabIndex = 0
        '
        '
        'noticeSectionPanel
        '
        Me.noticeSectionPanel.Controls.Add(Me.noticeList)
        Me.noticeSectionPanel.Controls.Add(Me.lblNoticeHint)
        Me.noticeSectionPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.noticeSectionPanel.Location = New System.Drawing.Point(0, 0)
        Me.noticeSectionPanel.Name = "noticeSectionPanel"
        Me.noticeSectionPanel.Padding = New System.Windows.Forms.Padding(10)
        Me.noticeSectionPanel.Size = New System.Drawing.Size(824, 205)
        Me.noticeSectionPanel.TabIndex = 2
        Me.noticeSectionPanel.Visible = False
        '
        'noticeList
        '
        Me.noticeList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.noticeList.FormattingEnabled = True
        Me.noticeList.IntegralHeight = False
        Me.noticeList.ItemHeight = 20
        Me.noticeList.Location = New System.Drawing.Point(10, 42)
        Me.noticeList.Name = "noticeList"
        Me.noticeList.SelectionMode = System.Windows.Forms.SelectionMode.None
        Me.noticeList.Size = New System.Drawing.Size(804, 153)
        Me.noticeList.TabIndex = 1
        '
        'lblNoticeHint
        '
        Me.lblNoticeHint.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblNoticeHint.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblNoticeHint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.lblNoticeHint.Location = New System.Drawing.Point(10, 10)
        Me.lblNoticeHint.Name = "lblNoticeHint"
        Me.lblNoticeHint.Size = New System.Drawing.Size(804, 32)
        Me.lblNoticeHint.TabIndex = 0
        Me.lblNoticeHint.Text = "Latest notices and admin messages"
        Me.lblNoticeHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'leaveSectionPanel
        '
        Me.leaveSectionPanel.Controls.Add(Me.leaveLayout)
        Me.leaveSectionPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.leaveSectionPanel.Location = New System.Drawing.Point(0, 0)
        Me.leaveSectionPanel.Name = "leaveSectionPanel"
        Me.leaveSectionPanel.Padding = New System.Windows.Forms.Padding(5)
        Me.leaveSectionPanel.Size = New System.Drawing.Size(824, 205)
        Me.leaveSectionPanel.TabIndex = 1
        Me.leaveSectionPanel.Visible = False
        '
        'leaveLayout
        '
        Me.leaveLayout.ColumnCount = 2
        Me.leaveLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.leaveLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.leaveLayout.Controls.Add(Me.leaveBalanceGroup, 0, 0)
        Me.leaveLayout.Controls.Add(Me.leaveRequestsGroup, 1, 0)
        Me.leaveLayout.Controls.Add(Me.leaveFormPanel, 0, 1)
        Me.leaveLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.leaveLayout.Location = New System.Drawing.Point(5, 5)
        Me.leaveLayout.Name = "leaveLayout"
        Me.leaveLayout.RowCount = 2
        Me.leaveLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.leaveLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leaveLayout.Size = New System.Drawing.Size(814, 195)
        Me.leaveLayout.TabIndex = 0
        '
        'leaveBalanceGroup
        '
        Me.leaveBalanceGroup.Controls.Add(Me.gridLeaveBalance)
        Me.leaveBalanceGroup.Dock = System.Windows.Forms.DockStyle.Fill
        Me.leaveBalanceGroup.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.leaveBalanceGroup.Location = New System.Drawing.Point(3, 3)
        Me.leaveBalanceGroup.Name = "leaveBalanceGroup"
        Me.leaveBalanceGroup.Padding = New System.Windows.Forms.Padding(8)
        Me.leaveBalanceGroup.Size = New System.Drawing.Size(401, 1)
        Me.leaveBalanceGroup.TabIndex = 0
        Me.leaveBalanceGroup.TabStop = False
        Me.leaveBalanceGroup.Text = "Leave Balance"
        '
        'gridLeaveBalance
        '
        Me.gridLeaveBalance.AllowUserToAddRows = False
        Me.gridLeaveBalance.AllowUserToDeleteRows = False
        Me.gridLeaveBalance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.gridLeaveBalance.BackgroundColor = System.Drawing.Color.White
        Me.gridLeaveBalance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridLeaveBalance.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridLeaveBalance.Location = New System.Drawing.Point(8, 35)
        Me.gridLeaveBalance.MultiSelect = False
        Me.gridLeaveBalance.Name = "gridLeaveBalance"
        Me.gridLeaveBalance.ReadOnly = True
        Me.gridLeaveBalance.RowHeadersVisible = False
        Me.gridLeaveBalance.RowHeadersWidth = 62
        Me.gridLeaveBalance.RowTemplate.Height = 28
        Me.gridLeaveBalance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gridLeaveBalance.Size = New System.Drawing.Size(385, 0)
        Me.gridLeaveBalance.TabIndex = 0
        '
        'leaveRequestsGroup
        '
        Me.leaveRequestsGroup.Controls.Add(Me.gridLeaveRequests)
        Me.leaveRequestsGroup.Dock = System.Windows.Forms.DockStyle.Fill
        Me.leaveRequestsGroup.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.leaveRequestsGroup.Location = New System.Drawing.Point(410, 3)
        Me.leaveRequestsGroup.Name = "leaveRequestsGroup"
        Me.leaveRequestsGroup.Padding = New System.Windows.Forms.Padding(8)
        Me.leaveRequestsGroup.Size = New System.Drawing.Size(401, 1)
        Me.leaveRequestsGroup.TabIndex = 1
        Me.leaveRequestsGroup.TabStop = False
        Me.leaveRequestsGroup.Text = "Recent Leave Requests"
        '
        'gridLeaveRequests
        '
        Me.gridLeaveRequests.AllowUserToAddRows = False
        Me.gridLeaveRequests.AllowUserToDeleteRows = False
        Me.gridLeaveRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.gridLeaveRequests.BackgroundColor = System.Drawing.Color.White
        Me.gridLeaveRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridLeaveRequests.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridLeaveRequests.Location = New System.Drawing.Point(8, 35)
        Me.gridLeaveRequests.MultiSelect = False
        Me.gridLeaveRequests.Name = "gridLeaveRequests"
        Me.gridLeaveRequests.ReadOnly = True
        Me.gridLeaveRequests.RowHeadersVisible = False
        Me.gridLeaveRequests.RowHeadersWidth = 62
        Me.gridLeaveRequests.RowTemplate.Height = 28
        Me.gridLeaveRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gridLeaveRequests.Size = New System.Drawing.Size(385, 0)
        Me.gridLeaveRequests.TabIndex = 0
        '
        'leaveFormPanel
        '
        Me.leaveFormPanel.AutoSize = True
        Me.leaveFormPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.leaveLayout.SetColumnSpan(Me.leaveFormPanel, 2)
        Me.leaveFormPanel.Controls.Add(Me.leaveFormLayout)
        Me.leaveFormPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.leaveFormPanel.Location = New System.Drawing.Point(3, -80)
        Me.leaveFormPanel.Name = "leaveFormPanel"
        Me.leaveFormPanel.Padding = New System.Windows.Forms.Padding(10, 5, 10, 5)
        Me.leaveFormPanel.Size = New System.Drawing.Size(808, 272)
        Me.leaveFormPanel.TabIndex = 2
        '
        'leaveFormLayout
        '
        Me.leaveFormLayout.AutoSize = True
        Me.leaveFormLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.leaveFormLayout.ColumnCount = 2
        Me.leaveFormLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.leaveFormLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.leaveFormLayout.Controls.Add(Me.lblLeaveType, 0, 0)
        Me.leaveFormLayout.Controls.Add(Me.cmbLeaveType, 1, 0)
        Me.leaveFormLayout.Controls.Add(Me.lblLeaveStart, 0, 1)
        Me.leaveFormLayout.Controls.Add(Me.dtpLeaveStart, 1, 1)
        Me.leaveFormLayout.Controls.Add(Me.lblLeaveEnd, 0, 2)
        Me.leaveFormLayout.Controls.Add(Me.dtpLeaveEnd, 1, 2)
        Me.leaveFormLayout.Controls.Add(Me.lblLeaveReason, 0, 3)
        Me.leaveFormLayout.Controls.Add(Me.txtLeaveReason, 1, 3)
        Me.leaveFormLayout.Controls.Add(Me.lblLeaveDuration, 1, 4)
        Me.leaveFormLayout.Controls.Add(Me.btnSubmitLeave, 1, 5)
        Me.leaveFormLayout.Controls.Add(Me.lblLeaveFormStatus, 1, 6)
        Me.leaveFormLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.leaveFormLayout.Location = New System.Drawing.Point(10, 5)
        Me.leaveFormLayout.Name = "leaveFormLayout"
        Me.leaveFormLayout.RowCount = 7
        Me.leaveFormLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leaveFormLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leaveFormLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leaveFormLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leaveFormLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leaveFormLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leaveFormLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.leaveFormLayout.Size = New System.Drawing.Size(788, 262)
        Me.leaveFormLayout.TabIndex = 0
        '
        'lblLeaveType
        '
        Me.lblLeaveType.AutoSize = True
        Me.lblLeaveType.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLeaveType.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblLeaveType.Location = New System.Drawing.Point(3, 0)
        Me.lblLeaveType.Name = "lblLeaveType"
        Me.lblLeaveType.Size = New System.Drawing.Size(102, 34)
        Me.lblLeaveType.TabIndex = 0
        Me.lblLeaveType.Text = "Leave Type"
        Me.lblLeaveType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cmbLeaveType
        '
        Me.cmbLeaveType.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbLeaveType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLeaveType.FormattingEnabled = True
        Me.cmbLeaveType.Location = New System.Drawing.Point(111, 3)
        Me.cmbLeaveType.Name = "cmbLeaveType"
        Me.cmbLeaveType.Size = New System.Drawing.Size(674, 28)
        Me.cmbLeaveType.TabIndex = 1
        '
        'lblLeaveStart
        '
        Me.lblLeaveStart.AutoSize = True
        Me.lblLeaveStart.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLeaveStart.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblLeaveStart.Location = New System.Drawing.Point(3, 34)
        Me.lblLeaveStart.Name = "lblLeaveStart"
        Me.lblLeaveStart.Size = New System.Drawing.Size(102, 32)
        Me.lblLeaveStart.TabIndex = 2
        Me.lblLeaveStart.Text = "Start Date"
        Me.lblLeaveStart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dtpLeaveStart
        '
        Me.dtpLeaveStart.Dock = System.Windows.Forms.DockStyle.Left
        Me.dtpLeaveStart.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpLeaveStart.Location = New System.Drawing.Point(111, 37)
        Me.dtpLeaveStart.Name = "dtpLeaveStart"
        Me.dtpLeaveStart.Size = New System.Drawing.Size(200, 26)
        Me.dtpLeaveStart.TabIndex = 3
        '
        'lblLeaveEnd
        '
        Me.lblLeaveEnd.AutoSize = True
        Me.lblLeaveEnd.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLeaveEnd.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblLeaveEnd.Location = New System.Drawing.Point(3, 66)
        Me.lblLeaveEnd.Name = "lblLeaveEnd"
        Me.lblLeaveEnd.Size = New System.Drawing.Size(102, 32)
        Me.lblLeaveEnd.TabIndex = 4
        Me.lblLeaveEnd.Text = "End Date"
        Me.lblLeaveEnd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dtpLeaveEnd
        '
        Me.dtpLeaveEnd.Dock = System.Windows.Forms.DockStyle.Left
        Me.dtpLeaveEnd.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpLeaveEnd.Location = New System.Drawing.Point(111, 69)
        Me.dtpLeaveEnd.Name = "dtpLeaveEnd"
        Me.dtpLeaveEnd.Size = New System.Drawing.Size(200, 26)
        Me.dtpLeaveEnd.TabIndex = 5
        '
        'lblLeaveReason
        '
        Me.lblLeaveReason.AutoSize = True
        Me.lblLeaveReason.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLeaveReason.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblLeaveReason.Location = New System.Drawing.Point(3, 98)
        Me.lblLeaveReason.Name = "lblLeaveReason"
        Me.lblLeaveReason.Size = New System.Drawing.Size(102, 62)
        Me.lblLeaveReason.TabIndex = 6
        Me.lblLeaveReason.Text = "Reason"
        Me.lblLeaveReason.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtLeaveReason
        '
        Me.txtLeaveReason.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtLeaveReason.Location = New System.Drawing.Point(111, 101)
        Me.txtLeaveReason.MaxLength = 500
        Me.txtLeaveReason.Multiline = True
        Me.txtLeaveReason.Name = "txtLeaveReason"
        Me.txtLeaveReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtLeaveReason.Size = New System.Drawing.Size(674, 56)
        Me.txtLeaveReason.TabIndex = 7
        '
        'lblLeaveDuration
        '
        Me.lblLeaveDuration.AutoSize = True
        Me.lblLeaveDuration.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLeaveDuration.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblLeaveDuration.Location = New System.Drawing.Point(111, 160)
        Me.lblLeaveDuration.Margin = New System.Windows.Forms.Padding(3, 0, 3, 8)
        Me.lblLeaveDuration.Name = "lblLeaveDuration"
        Me.lblLeaveDuration.Size = New System.Drawing.Size(674, 22)
        Me.lblLeaveDuration.TabIndex = 8
        Me.lblLeaveDuration.Text = "Total Days: 1"
        '
        'btnSubmitLeave
        '
        Me.btnSubmitLeave.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(74, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnSubmitLeave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSubmitLeave.FlatAppearance.BorderSize = 0
        Me.btnSubmitLeave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSubmitLeave.ForeColor = System.Drawing.Color.White
        Me.btnSubmitLeave.Location = New System.Drawing.Point(111, 193)
        Me.btnSubmitLeave.Margin = New System.Windows.Forms.Padding(3, 3, 3, 8)
        Me.btnSubmitLeave.Name = "btnSubmitLeave"
        Me.btnSubmitLeave.Size = New System.Drawing.Size(160, 36)
        Me.btnSubmitLeave.TabIndex = 9
        Me.btnSubmitLeave.Text = "Submit Request"
        Me.btnSubmitLeave.UseVisualStyleBackColor = False
        '
        'lblLeaveFormStatus
        '
        Me.lblLeaveFormStatus.AutoSize = True
        Me.lblLeaveFormStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLeaveFormStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(211, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(47, Byte), Integer))
        Me.lblLeaveFormStatus.Location = New System.Drawing.Point(111, 237)
        Me.lblLeaveFormStatus.Margin = New System.Windows.Forms.Padding(3, 0, 3, 5)
        Me.lblLeaveFormStatus.Name = "lblLeaveFormStatus"
        Me.lblLeaveFormStatus.Size = New System.Drawing.Size(674, 20)
        Me.lblLeaveFormStatus.TabIndex = 10
        '
        'attendanceSectionPanel
        '
        Me.attendanceSectionPanel.Controls.Add(Me.gridAttendance)
        Me.attendanceSectionPanel.Controls.Add(Me.attendanceSummaryPanel)
        Me.attendanceSectionPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.attendanceSectionPanel.Location = New System.Drawing.Point(0, 0)
        Me.attendanceSectionPanel.Name = "attendanceSectionPanel"
        Me.attendanceSectionPanel.Padding = New System.Windows.Forms.Padding(5)
        Me.attendanceSectionPanel.Size = New System.Drawing.Size(824, 205)
        Me.attendanceSectionPanel.TabIndex = 0
        Me.attendanceSectionPanel.Visible = False
        '
        'gridAttendance
        '
        Me.gridAttendance.AllowUserToAddRows = False
        Me.gridAttendance.AllowUserToDeleteRows = False
        Me.gridAttendance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.gridAttendance.BackgroundColor = System.Drawing.Color.White
        Me.gridAttendance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridAttendance.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridAttendance.Location = New System.Drawing.Point(5, 40)
        Me.gridAttendance.MultiSelect = False
        Me.gridAttendance.Name = "gridAttendance"
        Me.gridAttendance.ReadOnly = True
        Me.gridAttendance.RowHeadersVisible = False
        Me.gridAttendance.RowHeadersWidth = 62
        Me.gridAttendance.RowTemplate.Height = 28
        Me.gridAttendance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gridAttendance.Size = New System.Drawing.Size(814, 160)
        Me.gridAttendance.TabIndex = 1
        '
        'attendanceSummaryPanel
        '
        Me.attendanceSummaryPanel.AutoSize = True
        Me.attendanceSummaryPanel.Controls.Add(Me.lblAttendanceSummary)
        Me.attendanceSummaryPanel.Controls.Add(Me.lblAttendancePresent)
        Me.attendanceSummaryPanel.Controls.Add(Me.lblAttendanceAbsent)
        Me.attendanceSummaryPanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.attendanceSummaryPanel.Location = New System.Drawing.Point(5, 5)
        Me.attendanceSummaryPanel.Name = "attendanceSummaryPanel"
        Me.attendanceSummaryPanel.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.attendanceSummaryPanel.Size = New System.Drawing.Size(814, 35)
        Me.attendanceSummaryPanel.TabIndex = 0
        Me.attendanceSummaryPanel.WrapContents = False
        '
        'lblAttendanceSummary
        '
        Me.lblAttendanceSummary.AutoSize = True
        Me.lblAttendanceSummary.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblAttendanceSummary.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(76, Byte), Integer))
        Me.lblAttendanceSummary.Location = New System.Drawing.Point(3, 0)
        Me.lblAttendanceSummary.Margin = New System.Windows.Forms.Padding(3, 0, 25, 0)
        Me.lblAttendanceSummary.Name = "lblAttendanceSummary"
        Me.lblAttendanceSummary.Size = New System.Drawing.Size(107, 25)
        Me.lblAttendanceSummary.TabIndex = 0
        Me.lblAttendanceSummary.Text = "Records: 0"
        '
        'lblAttendancePresent
        '
        Me.lblAttendancePresent.AutoSize = True
        Me.lblAttendancePresent.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAttendancePresent.Location = New System.Drawing.Point(138, 0)
        Me.lblAttendancePresent.Margin = New System.Windows.Forms.Padding(3, 0, 25, 0)
        Me.lblAttendancePresent.Name = "lblAttendancePresent"
        Me.lblAttendancePresent.Size = New System.Drawing.Size(92, 25)
        Me.lblAttendancePresent.TabIndex = 1
        Me.lblAttendancePresent.Text = "Present: 0"
        '
        'lblAttendanceAbsent
        '
        Me.lblAttendanceAbsent.AutoSize = True
        Me.lblAttendanceAbsent.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAttendanceAbsent.Location = New System.Drawing.Point(258, 0)
        Me.lblAttendanceAbsent.Name = "lblAttendanceAbsent"
        Me.lblAttendanceAbsent.Size = New System.Drawing.Size(77, 25)
        Me.lblAttendanceAbsent.TabIndex = 2
        Me.lblAttendanceAbsent.Text = "Other: 0"
        '
        'EmployeeDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1184, 681)
        Me.Controls.Add(Me.layoutRoot)
        Me.Name = "EmployeeDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Employee Dashboard"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.layoutRoot.ResumeLayout(False)
        Me.navPanel.ResumeLayout(False)
        Me.navLayout.ResumeLayout(False)
        Me.navLayout.PerformLayout()
        Me.contentLayout.ResumeLayout(False)
        Me.headerPanel.ResumeLayout(False)
        Me.headerPanel.PerformLayout()
        Me.contentPanel.ResumeLayout(False)
        Me.contentInnerLayout.ResumeLayout(False)
        Me.contentInnerLayout.PerformLayout()
        Me.cardsLayout.ResumeLayout(False)
        Me.cardAttendance.ResumeLayout(False)
        Me.cardAttendance.PerformLayout()
        Me.cardLeave.ResumeLayout(False)
        Me.cardLeave.PerformLayout()
        Me.cardNotice.ResumeLayout(False)
        Me.cardNotice.PerformLayout()
        Me.sectionContentPanel.ResumeLayout(False)
        Me.settingsSectionPanel.ResumeLayout(False)
        Me.noticeSectionPanel.ResumeLayout(False)
        Me.leaveSectionPanel.ResumeLayout(False)
        Me.leaveLayout.ResumeLayout(False)
        Me.leaveLayout.PerformLayout()
        Me.leaveBalanceGroup.ResumeLayout(False)
        CType(Me.gridLeaveBalance, System.ComponentModel.ISupportInitialize).EndInit()
        Me.leaveRequestsGroup.ResumeLayout(False)
        CType(Me.gridLeaveRequests, System.ComponentModel.ISupportInitialize).EndInit()
        Me.leaveFormPanel.ResumeLayout(False)
        Me.leaveFormPanel.PerformLayout()
        Me.leaveFormLayout.ResumeLayout(False)
        Me.leaveFormLayout.PerformLayout()
        Me.attendanceSectionPanel.ResumeLayout(False)
        Me.attendanceSectionPanel.PerformLayout()
        CType(Me.gridAttendance, System.ComponentModel.ISupportInitialize).EndInit()
        Me.attendanceSummaryPanel.ResumeLayout(False)
        Me.attendanceSummaryPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents layoutRoot As TableLayoutPanel
    Friend WithEvents navPanel As Panel
    Friend WithEvents navLayout As TableLayoutPanel
    Friend WithEvents lblMenuTitle As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnAttendance As Button
    Friend WithEvents btnLeaveRequest As Button
    Friend WithEvents btnNotice As Button
    Friend WithEvents btnSettings As Button
    Friend WithEvents navSpacer As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents contentLayout As TableLayoutPanel
    Friend WithEvents headerPanel As Panel
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblSubHeader As Label
    Friend WithEvents contentPanel As Panel
    Friend WithEvents contentInnerLayout As TableLayoutPanel
    Friend WithEvents lblActiveSection As Label
    Friend WithEvents lblSectionDescription As Label
    Friend WithEvents cardsLayout As FlowLayoutPanel
    Friend WithEvents cardAttendance As Panel
    Friend WithEvents lblAttendanceTitle As Label
    Friend WithEvents lblAttendanceValue As Label
    Friend WithEvents cardLeave As Panel
    Friend WithEvents lblLeaveTitle As Label
    Friend WithEvents lblLeaveValue As Label
    Friend WithEvents cardNotice As Panel
    Friend WithEvents lblNoticeTitle As Label
    Friend WithEvents lblNoticeValue As Label
    Friend WithEvents sectionContentPanel As Panel
    Friend WithEvents attendanceSectionPanel As Panel
    Friend WithEvents attendanceSummaryPanel As FlowLayoutPanel
    Friend WithEvents lblAttendanceSummary As Label
    Friend WithEvents lblAttendancePresent As Label
    Friend WithEvents lblAttendanceAbsent As Label
    Friend WithEvents gridAttendance As DataGridView
    Friend WithEvents leaveSectionPanel As Panel
    Friend WithEvents leaveLayout As TableLayoutPanel
    Friend WithEvents leaveBalanceGroup As GroupBox
    Friend WithEvents gridLeaveBalance As DataGridView
    Friend WithEvents leaveRequestsGroup As GroupBox
    Friend WithEvents gridLeaveRequests As DataGridView
    Friend WithEvents leaveFormPanel As Panel
    Friend WithEvents leaveFormLayout As TableLayoutPanel
    Friend WithEvents lblLeaveType As Label
    Friend WithEvents cmbLeaveType As ComboBox
    Friend WithEvents lblLeaveStart As Label
    Friend WithEvents dtpLeaveStart As DateTimePicker
    Friend WithEvents lblLeaveEnd As Label
    Friend WithEvents dtpLeaveEnd As DateTimePicker
    Friend WithEvents lblLeaveReason As Label
    Friend WithEvents txtLeaveReason As TextBox
    Friend WithEvents lblLeaveDuration As Label
    Friend WithEvents btnSubmitLeave As Button
    Friend WithEvents lblLeaveFormStatus As Label
    Friend WithEvents noticeSectionPanel As Panel
    Friend WithEvents noticeList As ListBox
    Friend WithEvents lblNoticeHint As Label
    Friend WithEvents settingsSectionPanel As Panel
    Friend WithEvents passwordSettingsControl As PasswordSettingsControl
End Class
