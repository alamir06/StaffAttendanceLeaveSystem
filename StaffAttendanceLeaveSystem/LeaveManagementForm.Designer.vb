<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LeaveManagementForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Me.components = New System.ComponentModel.Container()
        Me.layoutRoot = New System.Windows.Forms.TableLayoutPanel()
        Me.filterPanel = New System.Windows.Forms.Panel()
        Me.btnResetFilter = New System.Windows.Forms.Button()
        Me.btnApplyFilter = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.cmbStatusFilter = New System.Windows.Forms.ComboBox()
        Me.lblStatusFilter = New System.Windows.Forms.Label()
        Me.panelCustomRange = New System.Windows.Forms.Panel()
        Me.dtpTo = New System.Windows.Forms.DateTimePicker()
        Me.lblTo = New System.Windows.Forms.Label()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.lblFrom = New System.Windows.Forms.Label()
        Me.cmbRange = New System.Windows.Forms.ComboBox()
        Me.lblRange = New System.Windows.Forms.Label()
        Me.summaryPanel = New System.Windows.Forms.FlowLayoutPanel()
        Me.cardTotal = New System.Windows.Forms.Panel()
        Me.lblTotalValue = New System.Windows.Forms.Label()
        Me.lblTotalTitle = New System.Windows.Forms.Label()
        Me.cardPending = New System.Windows.Forms.Panel()
        Me.lblPendingValue = New System.Windows.Forms.Label()
        Me.lblPendingTitle = New System.Windows.Forms.Label()
        Me.cardApproved = New System.Windows.Forms.Panel()
        Me.lblApprovedValue = New System.Windows.Forms.Label()
        Me.lblApprovedTitle = New System.Windows.Forms.Label()
        Me.cardToday = New System.Windows.Forms.Panel()
        Me.lblTodayValue = New System.Windows.Forms.Label()
        Me.lblTodayTitle = New System.Windows.Forms.Label()
        Me.gridLeaveRequests = New System.Windows.Forms.DataGridView()
        Me.leaveBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.actionPanel = New System.Windows.Forms.Panel()
        Me.btnReject = New System.Windows.Forms.Button()
        Me.btnApprove = New System.Windows.Forms.Button()
        Me.txtAdminComment = New System.Windows.Forms.TextBox()
        Me.lblComment = New System.Windows.Forms.Label()
        Me.lblSelectedInfo = New System.Windows.Forms.Label()
        Me.lblSelectionTitle = New System.Windows.Forms.Label()
        Me.lblActionStatus = New System.Windows.Forms.Label()
        Me.layoutRoot.SuspendLayout()
        Me.filterPanel.SuspendLayout()
        Me.panelCustomRange.SuspendLayout()
        Me.summaryPanel.SuspendLayout()
        Me.cardTotal.SuspendLayout()
        Me.cardPending.SuspendLayout()
        Me.cardApproved.SuspendLayout()
        Me.cardToday.SuspendLayout()
        CType(Me.gridLeaveRequests, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.leaveBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.actionPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'layoutRoot
        '
        Me.layoutRoot.ColumnCount = 1
        Me.layoutRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.layoutRoot.Controls.Add(Me.filterPanel, 0, 0)
        Me.layoutRoot.Controls.Add(Me.summaryPanel, 0, 1)
        Me.layoutRoot.Controls.Add(Me.gridLeaveRequests, 0, 2)
        Me.layoutRoot.Controls.Add(Me.actionPanel, 0, 3)
        Me.layoutRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.layoutRoot.Location = New System.Drawing.Point(0, 0)
        Me.layoutRoot.Name = "layoutRoot"
        Me.layoutRoot.RowCount = 4
        Me.layoutRoot.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.layoutRoot.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.layoutRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.layoutRoot.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.layoutRoot.Size = New System.Drawing.Size(1100, 720)
        Me.layoutRoot.TabIndex = 0
        '
        'filterPanel
        '
        Me.filterPanel.BackColor = System.Drawing.Color.White
        Me.filterPanel.Controls.Add(Me.btnResetFilter)
        Me.filterPanel.Controls.Add(Me.btnApplyFilter)
        Me.filterPanel.Controls.Add(Me.txtSearch)
        Me.filterPanel.Controls.Add(Me.lblSearch)
        Me.filterPanel.Controls.Add(Me.cmbStatusFilter)
        Me.filterPanel.Controls.Add(Me.lblStatusFilter)
        Me.filterPanel.Controls.Add(Me.panelCustomRange)
        Me.filterPanel.Controls.Add(Me.cmbRange)
        Me.filterPanel.Controls.Add(Me.lblRange)
        Me.filterPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.filterPanel.Location = New System.Drawing.Point(15, 15)
        Me.filterPanel.Margin = New System.Windows.Forms.Padding(15, 15, 15, 10)
        Me.filterPanel.Name = "filterPanel"
        Me.filterPanel.Padding = New System.Windows.Forms.Padding(20)
        Me.filterPanel.Size = New System.Drawing.Size(1070, 140)
        Me.filterPanel.TabIndex = 0
        '
        'btnResetFilter
        '
        Me.btnResetFilter.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnResetFilter.BackColor = System.Drawing.Color.WhiteSmoke
        Me.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnResetFilter.Location = New System.Drawing.Point(932, 92)
        Me.btnResetFilter.Name = "btnResetFilter"
        Me.btnResetFilter.Size = New System.Drawing.Size(110, 36)
        Me.btnResetFilter.TabIndex = 8
        Me.btnResetFilter.Text = "Reset"
        Me.btnResetFilter.UseVisualStyleBackColor = False
        '
        'btnApplyFilter
        '
        Me.btnApplyFilter.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnApplyFilter.BackColor = System.Drawing.Color.FromArgb(35, 74, 128)
        Me.btnApplyFilter.FlatAppearance.BorderSize = 0
        Me.btnApplyFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnApplyFilter.ForeColor = System.Drawing.Color.White
        Me.btnApplyFilter.Location = New System.Drawing.Point(816, 92)
        Me.btnApplyFilter.Name = "btnApplyFilter"
        Me.btnApplyFilter.Size = New System.Drawing.Size(110, 36)
        Me.btnApplyFilter.TabIndex = 7
        Me.btnApplyFilter.Text = "Apply"
        Me.btnApplyFilter.UseVisualStyleBackColor = False
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(96, 96)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(250, 26)
        Me.txtSearch.TabIndex = 5
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Location = New System.Drawing.Point(28, 100)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(63, 20)
        Me.lblSearch.TabIndex = 6
        Me.lblSearch.Text = "Search"
        '
        'cmbStatusFilter
        '
        Me.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatusFilter.FormattingEnabled = True
        Me.cmbStatusFilter.Items.AddRange(New Object() {"All", "Pending", "Approved", "Rejected"})
        Me.cmbStatusFilter.Location = New System.Drawing.Point(445, 34)
        Me.cmbStatusFilter.Name = "cmbStatusFilter"
        Me.cmbStatusFilter.Size = New System.Drawing.Size(180, 28)
        Me.cmbStatusFilter.TabIndex = 2
        '
        'lblStatusFilter
        '
        Me.lblStatusFilter.AutoSize = True
        Me.lblStatusFilter.Location = New System.Drawing.Point(371, 38)
        Me.lblStatusFilter.Name = "lblStatusFilter"
        Me.lblStatusFilter.Size = New System.Drawing.Size(58, 20)
        Me.lblStatusFilter.TabIndex = 4
        Me.lblStatusFilter.Text = "Status"
        '
        'panelCustomRange
        '
        Me.panelCustomRange.Controls.Add(Me.dtpTo)
        Me.panelCustomRange.Controls.Add(Me.lblTo)
        Me.panelCustomRange.Controls.Add(Me.dtpFrom)
        Me.panelCustomRange.Controls.Add(Me.lblFrom)
        Me.panelCustomRange.Location = New System.Drawing.Point(24, 60)
        Me.panelCustomRange.Name = "panelCustomRange"
        Me.panelCustomRange.Size = New System.Drawing.Size(601, 30)
        Me.panelCustomRange.TabIndex = 3
        Me.panelCustomRange.Visible = False
        '
        'dtpTo
        '
        Me.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTo.Location = New System.Drawing.Point(375, 2)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.Size = New System.Drawing.Size(160, 26)
        Me.dtpTo.TabIndex = 4
        '
        'lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Location = New System.Drawing.Point(333, 6)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New System.Drawing.Size(31, 20)
        Me.lblTo.TabIndex = 2
        Me.lblTo.Text = "To"
        '
        'dtpFrom
        '
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFrom.Location = New System.Drawing.Point(96, 2)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.Size = New System.Drawing.Size(160, 26)
        Me.dtpFrom.TabIndex = 3
        '
        'lblFrom
        '
        Me.lblFrom.AutoSize = True
        Me.lblFrom.Location = New System.Drawing.Point(15, 6)
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Size = New System.Drawing.Size(46, 20)
        Me.lblFrom.TabIndex = 0
        Me.lblFrom.Text = "From"
        '
        'cmbRange
        '
        Me.cmbRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRange.FormattingEnabled = True
        Me.cmbRange.Items.AddRange(New Object() {"Today", "This Week", "This Month", "This Year", "Custom"})
        Me.cmbRange.Location = New System.Drawing.Point(96, 34)
        Me.cmbRange.Name = "cmbRange"
        Me.cmbRange.Size = New System.Drawing.Size(250, 28)
        Me.cmbRange.TabIndex = 1
        '
        'lblRange
        '
        Me.lblRange.AutoSize = True
        Me.lblRange.Location = New System.Drawing.Point(25, 38)
        Me.lblRange.Name = "lblRange"
        Me.lblRange.Size = New System.Drawing.Size(61, 20)
        Me.lblRange.TabIndex = 0
        Me.lblRange.Text = "Range"
        '
        'summaryPanel
        '
        Me.summaryPanel.AutoSize = True
        Me.summaryPanel.Controls.Add(Me.cardTotal)
        Me.summaryPanel.Controls.Add(Me.cardPending)
        Me.summaryPanel.Controls.Add(Me.cardApproved)
        Me.summaryPanel.Controls.Add(Me.cardToday)
        Me.summaryPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.summaryPanel.Location = New System.Drawing.Point(15, 165)
        Me.summaryPanel.Margin = New System.Windows.Forms.Padding(15, 0, 15, 10)
        Me.summaryPanel.Name = "summaryPanel"
        Me.summaryPanel.Size = New System.Drawing.Size(1070, 140)
        Me.summaryPanel.TabIndex = 1
        '
        'cardTotal
        '
        Me.cardTotal.BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
        Me.cardTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cardTotal.Controls.Add(Me.lblTotalValue)
        Me.cardTotal.Controls.Add(Me.lblTotalTitle)
        Me.cardTotal.Location = New System.Drawing.Point(0, 0)
        Me.cardTotal.Margin = New System.Windows.Forms.Padding(0, 0, 15, 0)
        Me.cardTotal.Name = "cardTotal"
        Me.cardTotal.Padding = New System.Windows.Forms.Padding(20)
        Me.cardTotal.Size = New System.Drawing.Size(220, 140)
        Me.cardTotal.TabIndex = 0
        '
        'lblTotalValue
        '
        Me.lblTotalValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(24, 44, 76)
        Me.lblTotalValue.Location = New System.Drawing.Point(20, 62)
        Me.lblTotalValue.Name = "lblTotalValue"
        Me.lblTotalValue.Size = New System.Drawing.Size(178, 56)
        Me.lblTotalValue.TabIndex = 1
        Me.lblTotalValue.Text = "0"
        Me.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTotalTitle
        '
        Me.lblTotalTitle.AutoSize = True
        Me.lblTotalTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTotalTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.lblTotalTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblTotalTitle.Name = "lblTotalTitle"
        Me.lblTotalTitle.Size = New System.Drawing.Size(126, 25)
        Me.lblTotalTitle.TabIndex = 0
        Me.lblTotalTitle.Text = "Total Requests"
        '
        'cardPending
        '
        Me.cardPending.BackColor = System.Drawing.Color.FromArgb(255, 249, 230)
        Me.cardPending.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cardPending.Controls.Add(Me.lblPendingValue)
        Me.cardPending.Controls.Add(Me.lblPendingTitle)
        Me.cardPending.Location = New System.Drawing.Point(235, 0)
        Me.cardPending.Margin = New System.Windows.Forms.Padding(0, 0, 15, 0)
        Me.cardPending.Name = "cardPending"
        Me.cardPending.Padding = New System.Windows.Forms.Padding(20)
        Me.cardPending.Size = New System.Drawing.Size(220, 140)
        Me.cardPending.TabIndex = 1
        '
        'lblPendingValue
        '
        Me.lblPendingValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPendingValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblPendingValue.ForeColor = System.Drawing.Color.FromArgb(138, 83, 0)
        Me.lblPendingValue.Location = New System.Drawing.Point(20, 62)
        Me.lblPendingValue.Name = "lblPendingValue"
        Me.lblPendingValue.Size = New System.Drawing.Size(178, 56)
        Me.lblPendingValue.TabIndex = 1
        Me.lblPendingValue.Text = "0"
        Me.lblPendingValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblPendingTitle
        '
        Me.lblPendingTitle.AutoSize = True
        Me.lblPendingTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblPendingTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblPendingTitle.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.lblPendingTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblPendingTitle.Name = "lblPendingTitle"
        Me.lblPendingTitle.Size = New System.Drawing.Size(143, 25)
        Me.lblPendingTitle.TabIndex = 0
        Me.lblPendingTitle.Text = "Pending Count"
        '
        'cardApproved
        '
        Me.cardApproved.BackColor = System.Drawing.Color.FromArgb(232, 245, 233)
        Me.cardApproved.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cardApproved.Controls.Add(Me.lblApprovedValue)
        Me.cardApproved.Controls.Add(Me.lblApprovedTitle)
        Me.cardApproved.Location = New System.Drawing.Point(470, 0)
        Me.cardApproved.Margin = New System.Windows.Forms.Padding(0, 0, 15, 0)
        Me.cardApproved.Name = "cardApproved"
        Me.cardApproved.Padding = New System.Windows.Forms.Padding(20)
        Me.cardApproved.Size = New System.Drawing.Size(220, 140)
        Me.cardApproved.TabIndex = 2
        '
        'lblApprovedValue
        '
        Me.lblApprovedValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblApprovedValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblApprovedValue.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50)
        Me.lblApprovedValue.Location = New System.Drawing.Point(20, 62)
        Me.lblApprovedValue.Name = "lblApprovedValue"
        Me.lblApprovedValue.Size = New System.Drawing.Size(178, 56)
        Me.lblApprovedValue.TabIndex = 1
        Me.lblApprovedValue.Text = "0"
        Me.lblApprovedValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblApprovedTitle
        '
        Me.lblApprovedTitle.AutoSize = True
        Me.lblApprovedTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblApprovedTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblApprovedTitle.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.lblApprovedTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblApprovedTitle.Name = "lblApprovedTitle"
        Me.lblApprovedTitle.Size = New System.Drawing.Size(153, 25)
        Me.lblApprovedTitle.TabIndex = 0
        Me.lblApprovedTitle.Text = "Approved Count"
        '
        'cardToday
        '
        Me.cardToday.BackColor = System.Drawing.Color.FromArgb(230, 244, 255)
        Me.cardToday.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cardToday.Controls.Add(Me.lblTodayValue)
        Me.cardToday.Controls.Add(Me.lblTodayTitle)
        Me.cardToday.Location = New System.Drawing.Point(705, 0)
        Me.cardToday.Margin = New System.Windows.Forms.Padding(0, 0, 15, 0)
        Me.cardToday.Name = "cardToday"
        Me.cardToday.Padding = New System.Windows.Forms.Padding(20)
        Me.cardToday.Size = New System.Drawing.Size(220, 140)
        Me.cardToday.TabIndex = 3
        '
        'lblTodayValue
        '
        Me.lblTodayValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTodayValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTodayValue.ForeColor = System.Drawing.Color.FromArgb(21, 101, 192)
        Me.lblTodayValue.Location = New System.Drawing.Point(20, 62)
        Me.lblTodayValue.Name = "lblTodayValue"
        Me.lblTodayValue.Size = New System.Drawing.Size(178, 56)
        Me.lblTodayValue.TabIndex = 1
        Me.lblTodayValue.Text = "0"
        Me.lblTodayValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTodayTitle
        '
        Me.lblTodayTitle.AutoSize = True
        Me.lblTodayTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTodayTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTodayTitle.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.lblTodayTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblTodayTitle.Name = "lblTodayTitle"
        Me.lblTodayTitle.Size = New System.Drawing.Size(119, 25)
        Me.lblTodayTitle.TabIndex = 0
        Me.lblTodayTitle.Text = "Today Count"
        '
        'gridLeaveRequests
        '
        Me.gridLeaveRequests.AllowUserToAddRows = False
        Me.gridLeaveRequests.AllowUserToDeleteRows = False
        Me.gridLeaveRequests.AutoGenerateColumns = False
        Me.gridLeaveRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.gridLeaveRequests.BackgroundColor = System.Drawing.Color.White
        Me.gridLeaveRequests.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridLeaveRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridLeaveRequests.DataSource = Me.leaveBindingSource
        Me.gridLeaveRequests.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridLeaveRequests.Location = New System.Drawing.Point(15, 315)
        Me.gridLeaveRequests.Margin = New System.Windows.Forms.Padding(15, 0, 15, 10)
        Me.gridLeaveRequests.MultiSelect = False
        Me.gridLeaveRequests.Name = "gridLeaveRequests"
        Me.gridLeaveRequests.ReadOnly = True
        Me.gridLeaveRequests.RowHeadersVisible = False
        Me.gridLeaveRequests.RowTemplate.Height = 28
        Me.gridLeaveRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gridLeaveRequests.Size = New System.Drawing.Size(1070, 315)
        Me.gridLeaveRequests.TabIndex = 2
        '
        'actionPanel
        '
        Me.actionPanel.BackColor = System.Drawing.Color.White
        Me.actionPanel.Controls.Add(Me.btnReject)
        Me.actionPanel.Controls.Add(Me.btnApprove)
        Me.actionPanel.Controls.Add(Me.txtAdminComment)
        Me.actionPanel.Controls.Add(Me.lblComment)
        Me.actionPanel.Controls.Add(Me.lblSelectedInfo)
        Me.actionPanel.Controls.Add(Me.lblSelectionTitle)
        Me.actionPanel.Controls.Add(Me.lblActionStatus)
        Me.actionPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.actionPanel.Location = New System.Drawing.Point(15, 640)
        Me.actionPanel.Margin = New System.Windows.Forms.Padding(15, 0, 15, 15)
        Me.actionPanel.Name = "actionPanel"
        Me.actionPanel.Padding = New System.Windows.Forms.Padding(20)
        Me.actionPanel.Size = New System.Drawing.Size(1070, 65)
        Me.actionPanel.TabIndex = 3
        '
        'btnReject
        '
        Me.btnReject.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnReject.BackColor = System.Drawing.Color.FromArgb(211, 47, 47)
        Me.btnReject.FlatAppearance.BorderSize = 0
        Me.btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReject.ForeColor = System.Drawing.Color.White
        Me.btnReject.Location = New System.Drawing.Point(944, 20)
        Me.btnReject.Name = "btnReject"
        Me.btnReject.Size = New System.Drawing.Size(100, 32)
        Me.btnReject.TabIndex = 5
        Me.btnReject.Text = "Reject"
        Me.btnReject.UseVisualStyleBackColor = False
        '
        'btnApprove
        '
        Me.btnApprove.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnApprove.BackColor = System.Drawing.Color.FromArgb(35, 74, 128)
        Me.btnApprove.FlatAppearance.BorderSize = 0
        Me.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnApprove.ForeColor = System.Drawing.Color.White
        Me.btnApprove.Location = New System.Drawing.Point(838, 20)
        Me.btnApprove.Name = "btnApprove"
        Me.btnApprove.Size = New System.Drawing.Size(100, 32)
        Me.btnApprove.TabIndex = 4
        Me.btnApprove.Text = "Approve"
        Me.btnApprove.UseVisualStyleBackColor = False
        '
        'txtAdminComment
        '
        Me.txtAdminComment.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtAdminComment.Location = New System.Drawing.Point(566, 22)
        Me.txtAdminComment.Name = "txtAdminComment"
        Me.txtAdminComment.Size = New System.Drawing.Size(266, 26)
        Me.txtAdminComment.TabIndex = 3
        '
        'lblComment
        '
        Me.lblComment.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblComment.AutoSize = True
        Me.lblComment.Location = New System.Drawing.Point(466, 25)
        Me.lblComment.Name = "lblComment"
        Me.lblComment.Size = New System.Drawing.Size(83, 20)
        Me.lblComment.TabIndex = 4
        Me.lblComment.Text = "Comment"
        '
        'lblSelectedInfo
        '
        Me.lblSelectedInfo.AutoEllipsis = True
        Me.lblSelectedInfo.Location = New System.Drawing.Point(122, 24)
        Me.lblSelectedInfo.Name = "lblSelectedInfo"
        Me.lblSelectedInfo.Size = New System.Drawing.Size(338, 28)
        Me.lblSelectedInfo.TabIndex = 3
        Me.lblSelectedInfo.Text = "Select a request to review details"
        '
        'lblSelectionTitle
        '
        Me.lblSelectionTitle.AutoSize = True
        Me.lblSelectionTitle.Location = New System.Drawing.Point(22, 24)
        Me.lblSelectionTitle.Name = "lblSelectionTitle"
        Me.lblSelectionTitle.Size = New System.Drawing.Size(94, 20)
        Me.lblSelectionTitle.TabIndex = 2
        Me.lblSelectionTitle.Text = "Request Info"
        '
        'lblActionStatus
        '
        Me.lblActionStatus.AutoSize = True
        Me.lblActionStatus.ForeColor = System.Drawing.Color.FromArgb(211, 47, 47)
        Me.lblActionStatus.Location = New System.Drawing.Point(22, 0)
        Me.lblActionStatus.Name = "lblActionStatus"
        Me.lblActionStatus.Size = New System.Drawing.Size(0, 20)
        Me.lblActionStatus.TabIndex = 0
        '
        'LeaveManagementForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1100, 720)
        Me.Controls.Add(Me.layoutRoot)
        Me.Name = "LeaveManagementForm"
        Me.Text = "Leave Management"
        Me.layoutRoot.ResumeLayout(False)
        Me.layoutRoot.PerformLayout()
        Me.filterPanel.ResumeLayout(False)
        Me.filterPanel.PerformLayout()
        Me.panelCustomRange.ResumeLayout(False)
        Me.panelCustomRange.PerformLayout()
        Me.summaryPanel.ResumeLayout(False)
        Me.cardTotal.ResumeLayout(False)
        Me.cardTotal.PerformLayout()
        Me.cardPending.ResumeLayout(False)
        Me.cardPending.PerformLayout()
        Me.cardApproved.ResumeLayout(False)
        Me.cardApproved.PerformLayout()
        Me.cardToday.ResumeLayout(False)
        Me.cardToday.PerformLayout()
        CType(Me.gridLeaveRequests, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.leaveBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.actionPanel.ResumeLayout(False)
        Me.actionPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents layoutRoot As TableLayoutPanel
    Friend WithEvents filterPanel As Panel
    Friend WithEvents btnResetFilter As Button
    Friend WithEvents btnApplyFilter As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents lblSearch As Label
    Friend WithEvents cmbStatusFilter As ComboBox
    Friend WithEvents lblStatusFilter As Label
    Friend WithEvents panelCustomRange As Panel
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents lblTo As Label
    Friend WithEvents dtpFrom As DateTimePicker
    Friend WithEvents lblFrom As Label
    Friend WithEvents cmbRange As ComboBox
    Friend WithEvents lblRange As Label
    Friend WithEvents summaryPanel As FlowLayoutPanel
    Friend WithEvents cardTotal As Panel
    Friend WithEvents lblTotalValue As Label
    Friend WithEvents lblTotalTitle As Label
    Friend WithEvents cardPending As Panel
    Friend WithEvents lblPendingValue As Label
    Friend WithEvents lblPendingTitle As Label
    Friend WithEvents cardApproved As Panel
    Friend WithEvents lblApprovedValue As Label
    Friend WithEvents lblApprovedTitle As Label
    Friend WithEvents cardToday As Panel
    Friend WithEvents lblTodayValue As Label
    Friend WithEvents lblTodayTitle As Label
    Friend WithEvents gridLeaveRequests As DataGridView
    Friend WithEvents actionPanel As Panel
    Friend WithEvents btnReject As Button
    Friend WithEvents btnApprove As Button
    Friend WithEvents txtAdminComment As TextBox
    Friend WithEvents lblComment As Label
    Friend WithEvents lblSelectedInfo As Label
    Friend WithEvents lblSelectionTitle As Label
    Friend WithEvents lblActionStatus As Label
    Friend WithEvents leaveBindingSource As BindingSource
End Class
