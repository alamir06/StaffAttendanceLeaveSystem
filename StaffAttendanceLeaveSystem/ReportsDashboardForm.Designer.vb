<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ReportsDashboardForm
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
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.cmbStatusFilter = New System.Windows.Forms.ComboBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.panelCustomRange = New System.Windows.Forms.Panel()
        Me.dtpTo = New System.Windows.Forms.DateTimePicker()
        Me.lblTo = New System.Windows.Forms.Label()
        Me.dtpFrom = New System.Windows.Forms.DateTimePicker()
        Me.lblFrom = New System.Windows.Forms.Label()
        Me.cmbRange = New System.Windows.Forms.ComboBox()
        Me.lblRange = New System.Windows.Forms.Label()
        Me.cmbDataset = New System.Windows.Forms.ComboBox()
        Me.lblDataset = New System.Windows.Forms.Label()
        Me.summaryPanel = New System.Windows.Forms.FlowLayoutPanel()
        Me.cardAttendanceTotal = New System.Windows.Forms.Panel()
        Me.lblAttendanceTotalValue = New System.Windows.Forms.Label()
        Me.lblAttendanceTotalTitle = New System.Windows.Forms.Label()
        Me.cardAttendancePresent = New System.Windows.Forms.Panel()
        Me.lblAttendancePresentValue = New System.Windows.Forms.Label()
        Me.lblAttendancePresentTitle = New System.Windows.Forms.Label()
        Me.cardLeavePending = New System.Windows.Forms.Panel()
        Me.lblLeavePendingValue = New System.Windows.Forms.Label()
        Me.lblLeavePendingTitle = New System.Windows.Forms.Label()
        Me.cardLeaveApproved = New System.Windows.Forms.Panel()
        Me.lblLeaveApprovedValue = New System.Windows.Forms.Label()
        Me.lblLeaveApprovedTitle = New System.Windows.Forms.Label()
        Me.gridReport = New System.Windows.Forms.DataGridView()
        Me.reportBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.actionPanel = New System.Windows.Forms.Panel()
        Me.lblReportStatus = New System.Windows.Forms.Label()
        Me.layoutRoot.SuspendLayout()
        Me.filterPanel.SuspendLayout()
        Me.panelCustomRange.SuspendLayout()
        Me.summaryPanel.SuspendLayout()
        Me.cardAttendanceTotal.SuspendLayout()
        Me.cardAttendancePresent.SuspendLayout()
        Me.cardLeavePending.SuspendLayout()
        Me.cardLeaveApproved.SuspendLayout()
        CType(Me.gridReport, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.reportBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.actionPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'layoutRoot
        '
        Me.layoutRoot.ColumnCount = 1
        Me.layoutRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.layoutRoot.Controls.Add(Me.filterPanel, 0, 0)
        Me.layoutRoot.Controls.Add(Me.summaryPanel, 0, 1)
        Me.layoutRoot.Controls.Add(Me.gridReport, 0, 2)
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
        Me.filterPanel.Controls.Add(Me.btnRefresh)
        Me.filterPanel.Controls.Add(Me.btnExport)
        Me.filterPanel.Controls.Add(Me.txtSearch)
        Me.filterPanel.Controls.Add(Me.lblSearch)
        Me.filterPanel.Controls.Add(Me.cmbStatusFilter)
        Me.filterPanel.Controls.Add(Me.lblStatus)
        Me.filterPanel.Controls.Add(Me.panelCustomRange)
        Me.filterPanel.Controls.Add(Me.cmbRange)
        Me.filterPanel.Controls.Add(Me.lblRange)
        Me.filterPanel.Controls.Add(Me.cmbDataset)
        Me.filterPanel.Controls.Add(Me.lblDataset)
        Me.filterPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.filterPanel.Location = New System.Drawing.Point(15, 15)
        Me.filterPanel.Margin = New System.Windows.Forms.Padding(15, 15, 15, 10)
        Me.filterPanel.Name = "filterPanel"
        Me.filterPanel.Padding = New System.Windows.Forms.Padding(20)
        Me.filterPanel.Size = New System.Drawing.Size(1070, 150)
        Me.filterPanel.TabIndex = 0
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnRefresh.BackColor = System.Drawing.Color.FromArgb(35, 74, 128)
        Me.btnRefresh.FlatAppearance.BorderSize = 0
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefresh.ForeColor = System.Drawing.Color.White
        Me.btnRefresh.Location = New System.Drawing.Point(820, 98)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(110, 36)
        Me.btnRefresh.TabIndex = 7
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'btnExport
        '
        Me.btnExport.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnExport.BackColor = System.Drawing.Color.WhiteSmoke
        Me.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExport.Location = New System.Drawing.Point(938, 98)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(110, 36)
        Me.btnExport.TabIndex = 8
        Me.btnExport.Text = "Export CSV"
        Me.btnExport.UseVisualStyleBackColor = False
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(96, 102)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(250, 26)
        Me.txtSearch.TabIndex = 5
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Location = New System.Drawing.Point(27, 106)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(63, 20)
        Me.lblSearch.TabIndex = 6
        Me.lblSearch.Text = "Search"
        '
        'cmbStatusFilter
        '
        Me.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatusFilter.FormattingEnabled = True
        Me.cmbStatusFilter.Location = New System.Drawing.Point(445, 102)
        Me.cmbStatusFilter.Name = "cmbStatusFilter"
        Me.cmbStatusFilter.Size = New System.Drawing.Size(200, 28)
        Me.cmbStatusFilter.TabIndex = 6
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(376, 106)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(58, 20)
        Me.lblStatus.TabIndex = 4
        Me.lblStatus.Text = "Status"
        '
        'panelCustomRange
        '
        Me.panelCustomRange.Controls.Add(Me.dtpTo)
        Me.panelCustomRange.Controls.Add(Me.lblTo)
        Me.panelCustomRange.Controls.Add(Me.dtpFrom)
        Me.panelCustomRange.Controls.Add(Me.lblFrom)
        Me.panelCustomRange.Location = New System.Drawing.Point(24, 66)
        Me.panelCustomRange.Name = "panelCustomRange"
        Me.panelCustomRange.Size = New System.Drawing.Size(640, 30)
        Me.panelCustomRange.TabIndex = 3
        Me.panelCustomRange.Visible = False
        '
        'dtpTo
        '
        Me.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTo.Location = New System.Drawing.Point(386, 2)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.Size = New System.Drawing.Size(160, 26)
        Me.dtpTo.TabIndex = 4
        '
        'lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Location = New System.Drawing.Point(344, 6)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New System.Drawing.Size(31, 20)
        Me.lblTo.TabIndex = 2
        Me.lblTo.Text = "To"
        '
        'dtpFrom
        '
        Me.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFrom.Location = New System.Drawing.Point(102, 2)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.Size = New System.Drawing.Size(160, 26)
        Me.dtpFrom.TabIndex = 3
        '
        'lblFrom
        '
        Me.lblFrom.AutoSize = True
        Me.lblFrom.Location = New System.Drawing.Point(19, 6)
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
        Me.cmbRange.Location = New System.Drawing.Point(445, 34)
        Me.cmbRange.Name = "cmbRange"
        Me.cmbRange.Size = New System.Drawing.Size(200, 28)
        Me.cmbRange.TabIndex = 2
        '
        'lblRange
        '
        Me.lblRange.AutoSize = True
        Me.lblRange.Location = New System.Drawing.Point(376, 38)
        Me.lblRange.Name = "lblRange"
        Me.lblRange.Size = New System.Drawing.Size(61, 20)
        Me.lblRange.TabIndex = 2
        Me.lblRange.Text = "Range"
        '
        'cmbDataset
        '
        Me.cmbDataset.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDataset.FormattingEnabled = True
        Me.cmbDataset.Items.AddRange(New Object() {"Attendance", "Leave"})
        Me.cmbDataset.Location = New System.Drawing.Point(96, 34)
        Me.cmbDataset.Name = "cmbDataset"
        Me.cmbDataset.Size = New System.Drawing.Size(250, 28)
        Me.cmbDataset.TabIndex = 1
        '
        'lblDataset
        '
        Me.lblDataset.AutoSize = True
        Me.lblDataset.Location = New System.Drawing.Point(25, 38)
        Me.lblDataset.Name = "lblDataset"
        Me.lblDataset.Size = New System.Drawing.Size(66, 20)
        Me.lblDataset.TabIndex = 0
        Me.lblDataset.Text = "Dataset"
        '
        'summaryPanel
        '
        Me.summaryPanel.AutoSize = True
        Me.summaryPanel.Controls.Add(Me.cardAttendanceTotal)
        Me.summaryPanel.Controls.Add(Me.cardAttendancePresent)
        Me.summaryPanel.Controls.Add(Me.cardLeavePending)
        Me.summaryPanel.Controls.Add(Me.cardLeaveApproved)
        Me.summaryPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.summaryPanel.Location = New System.Drawing.Point(15, 175)
        Me.summaryPanel.Margin = New System.Windows.Forms.Padding(15, 0, 15, 10)
        Me.summaryPanel.Name = "summaryPanel"
        Me.summaryPanel.Size = New System.Drawing.Size(1070, 140)
        Me.summaryPanel.TabIndex = 1
        '
        'cardAttendanceTotal
        '
        Me.cardAttendanceTotal.BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
        Me.cardAttendanceTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cardAttendanceTotal.Controls.Add(Me.lblAttendanceTotalValue)
        Me.cardAttendanceTotal.Controls.Add(Me.lblAttendanceTotalTitle)
        Me.cardAttendanceTotal.Location = New System.Drawing.Point(0, 0)
        Me.cardAttendanceTotal.Margin = New System.Windows.Forms.Padding(0, 0, 15, 0)
        Me.cardAttendanceTotal.Name = "cardAttendanceTotal"
        Me.cardAttendanceTotal.Padding = New System.Windows.Forms.Padding(20)
        Me.cardAttendanceTotal.Size = New System.Drawing.Size(230, 140)
        Me.cardAttendanceTotal.TabIndex = 0
        '
        'lblAttendanceTotalValue
        '
        Me.lblAttendanceTotalValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblAttendanceTotalValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblAttendanceTotalValue.ForeColor = System.Drawing.Color.FromArgb(24, 44, 76)
        Me.lblAttendanceTotalValue.Location = New System.Drawing.Point(20, 62)
        Me.lblAttendanceTotalValue.Name = "lblAttendanceTotalValue"
        Me.lblAttendanceTotalValue.Size = New System.Drawing.Size(188, 56)
        Me.lblAttendanceTotalValue.TabIndex = 1
        Me.lblAttendanceTotalValue.Text = "0"
        Me.lblAttendanceTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblAttendanceTotalTitle
        '
        Me.lblAttendanceTotalTitle.AutoSize = True
        Me.lblAttendanceTotalTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblAttendanceTotalTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblAttendanceTotalTitle.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.lblAttendanceTotalTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblAttendanceTotalTitle.Name = "lblAttendanceTotalTitle"
        Me.lblAttendanceTotalTitle.Size = New System.Drawing.Size(155, 25)
        Me.lblAttendanceTotalTitle.TabIndex = 0
        Me.lblAttendanceTotalTitle.Text = "Attendance Days"
        '
        'cardAttendancePresent
        '
        Me.cardAttendancePresent.BackColor = System.Drawing.Color.FromArgb(232, 245, 233)
        Me.cardAttendancePresent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cardAttendancePresent.Controls.Add(Me.lblAttendancePresentValue)
        Me.cardAttendancePresent.Controls.Add(Me.lblAttendancePresentTitle)
        Me.cardAttendancePresent.Location = New System.Drawing.Point(245, 0)
        Me.cardAttendancePresent.Margin = New System.Windows.Forms.Padding(0, 0, 15, 0)
        Me.cardAttendancePresent.Name = "cardAttendancePresent"
        Me.cardAttendancePresent.Padding = New System.Windows.Forms.Padding(20)
        Me.cardAttendancePresent.Size = New System.Drawing.Size(230, 140)
        Me.cardAttendancePresent.TabIndex = 1
        '
        'lblAttendancePresentValue
        '
        Me.lblAttendancePresentValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblAttendancePresentValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblAttendancePresentValue.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50)
        Me.lblAttendancePresentValue.Location = New System.Drawing.Point(20, 62)
        Me.lblAttendancePresentValue.Name = "lblAttendancePresentValue"
        Me.lblAttendancePresentValue.Size = New System.Drawing.Size(188, 56)
        Me.lblAttendancePresentValue.TabIndex = 1
        Me.lblAttendancePresentValue.Text = "0"
        Me.lblAttendancePresentValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblAttendancePresentTitle
        '
        Me.lblAttendancePresentTitle.AutoSize = True
        Me.lblAttendancePresentTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblAttendancePresentTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblAttendancePresentTitle.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.lblAttendancePresentTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblAttendancePresentTitle.Name = "lblAttendancePresentTitle"
        Me.lblAttendancePresentTitle.Size = New System.Drawing.Size(166, 25)
        Me.lblAttendancePresentTitle.TabIndex = 0
        Me.lblAttendancePresentTitle.Text = "Present Attendance"
        '
        'cardLeavePending
        '
        Me.cardLeavePending.BackColor = System.Drawing.Color.FromArgb(255, 249, 230)
        Me.cardLeavePending.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cardLeavePending.Controls.Add(Me.lblLeavePendingValue)
        Me.cardLeavePending.Controls.Add(Me.lblLeavePendingTitle)
        Me.cardLeavePending.Location = New System.Drawing.Point(490, 0)
        Me.cardLeavePending.Margin = New System.Windows.Forms.Padding(0, 0, 15, 0)
        Me.cardLeavePending.Name = "cardLeavePending"
        Me.cardLeavePending.Padding = New System.Windows.Forms.Padding(20)
        Me.cardLeavePending.Size = New System.Drawing.Size(230, 140)
        Me.cardLeavePending.TabIndex = 2
        '
        'lblLeavePendingValue
        '
        Me.lblLeavePendingValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLeavePendingValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblLeavePendingValue.ForeColor = System.Drawing.Color.FromArgb(138, 83, 0)
        Me.lblLeavePendingValue.Location = New System.Drawing.Point(20, 62)
        Me.lblLeavePendingValue.Name = "lblLeavePendingValue"
        Me.lblLeavePendingValue.Size = New System.Drawing.Size(188, 56)
        Me.lblLeavePendingValue.TabIndex = 1
        Me.lblLeavePendingValue.Text = "0"
        Me.lblLeavePendingValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblLeavePendingTitle
        '
        Me.lblLeavePendingTitle.AutoSize = True
        Me.lblLeavePendingTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblLeavePendingTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblLeavePendingTitle.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.lblLeavePendingTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblLeavePendingTitle.Name = "lblLeavePendingTitle"
        Me.lblLeavePendingTitle.Size = New System.Drawing.Size(154, 25)
        Me.lblLeavePendingTitle.TabIndex = 0
        Me.lblLeavePendingTitle.Text = "Pending Requests"
        '
        'cardLeaveApproved
        '
        Me.cardLeaveApproved.BackColor = System.Drawing.Color.FromArgb(230, 244, 255)
        Me.cardLeaveApproved.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cardLeaveApproved.Controls.Add(Me.lblLeaveApprovedValue)
        Me.cardLeaveApproved.Controls.Add(Me.lblLeaveApprovedTitle)
        Me.cardLeaveApproved.Location = New System.Drawing.Point(735, 0)
        Me.cardLeaveApproved.Margin = New System.Windows.Forms.Padding(0, 0, 15, 0)
        Me.cardLeaveApproved.Name = "cardLeaveApproved"
        Me.cardLeaveApproved.Padding = New System.Windows.Forms.Padding(20)
        Me.cardLeaveApproved.Size = New System.Drawing.Size(230, 140)
        Me.cardLeaveApproved.TabIndex = 3
        '
        'lblLeaveApprovedValue
        '
        Me.lblLeaveApprovedValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLeaveApprovedValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblLeaveApprovedValue.ForeColor = System.Drawing.Color.FromArgb(21, 101, 192)
        Me.lblLeaveApprovedValue.Location = New System.Drawing.Point(20, 62)
        Me.lblLeaveApprovedValue.Name = "lblLeaveApprovedValue"
        Me.lblLeaveApprovedValue.Size = New System.Drawing.Size(188, 56)
        Me.lblLeaveApprovedValue.TabIndex = 1
        Me.lblLeaveApprovedValue.Text = "0"
        Me.lblLeaveApprovedValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblLeaveApprovedTitle
        '
        Me.lblLeaveApprovedTitle.AutoSize = True
        Me.lblLeaveApprovedTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblLeaveApprovedTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblLeaveApprovedTitle.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.lblLeaveApprovedTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblLeaveApprovedTitle.Name = "lblLeaveApprovedTitle"
        Me.lblLeaveApprovedTitle.Size = New System.Drawing.Size(171, 25)
        Me.lblLeaveApprovedTitle.TabIndex = 0
        Me.lblLeaveApprovedTitle.Text = "Approved Requests"
        '
        'gridReport
        '
        Me.gridReport.AllowUserToAddRows = False
        Me.gridReport.AllowUserToDeleteRows = False
        Me.gridReport.AutoGenerateColumns = True
        Me.gridReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.gridReport.BackgroundColor = System.Drawing.Color.White
        Me.gridReport.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.gridReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridReport.DataSource = Me.reportBindingSource
        Me.gridReport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridReport.Location = New System.Drawing.Point(15, 325)
        Me.gridReport.Margin = New System.Windows.Forms.Padding(15, 0, 15, 10)
        Me.gridReport.MultiSelect = False
        Me.gridReport.Name = "gridReport"
        Me.gridReport.ReadOnly = True
        Me.gridReport.RowHeadersVisible = False
        Me.gridReport.RowTemplate.Height = 28
        Me.gridReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.gridReport.Size = New System.Drawing.Size(1070, 315)
        Me.gridReport.TabIndex = 2
        '
        'actionPanel
        '
        Me.actionPanel.BackColor = System.Drawing.Color.White
        Me.actionPanel.Controls.Add(Me.lblReportStatus)
        Me.actionPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.actionPanel.Location = New System.Drawing.Point(15, 650)
        Me.actionPanel.Margin = New System.Windows.Forms.Padding(15, 0, 15, 15)
        Me.actionPanel.Name = "actionPanel"
        Me.actionPanel.Padding = New System.Windows.Forms.Padding(20)
        Me.actionPanel.Size = New System.Drawing.Size(1070, 55)
        Me.actionPanel.TabIndex = 3
        '
        'lblReportStatus
        '
        Me.lblReportStatus.AutoSize = True
        Me.lblReportStatus.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95)
        Me.lblReportStatus.Location = New System.Drawing.Point(23, 18)
        Me.lblReportStatus.Name = "lblReportStatus"
        Me.lblReportStatus.Size = New System.Drawing.Size(0, 20)
        Me.lblReportStatus.TabIndex = 0
        '
        'ReportsDashboardForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1100, 720)
        Me.Controls.Add(Me.layoutRoot)
        Me.Name = "ReportsDashboardForm"
        Me.Text = "Reports"
        Me.layoutRoot.ResumeLayout(False)
        Me.layoutRoot.PerformLayout()
        Me.filterPanel.ResumeLayout(False)
        Me.filterPanel.PerformLayout()
        Me.panelCustomRange.ResumeLayout(False)
        Me.panelCustomRange.PerformLayout()
        Me.summaryPanel.ResumeLayout(False)
        Me.cardAttendanceTotal.ResumeLayout(False)
        Me.cardAttendanceTotal.PerformLayout()
        Me.cardAttendancePresent.ResumeLayout(False)
        Me.cardAttendancePresent.PerformLayout()
        Me.cardLeavePending.ResumeLayout(False)
        Me.cardLeavePending.PerformLayout()
        Me.cardLeaveApproved.ResumeLayout(False)
        Me.cardLeaveApproved.PerformLayout()
        CType(Me.gridReport, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.reportBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.actionPanel.ResumeLayout(False)
        Me.actionPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents layoutRoot As TableLayoutPanel
    Friend WithEvents filterPanel As Panel
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnExport As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents lblSearch As Label
    Friend WithEvents cmbStatusFilter As ComboBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents panelCustomRange As Panel
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents lblTo As Label
    Friend WithEvents dtpFrom As DateTimePicker
    Friend WithEvents lblFrom As Label
    Friend WithEvents cmbRange As ComboBox
    Friend WithEvents lblRange As Label
    Friend WithEvents cmbDataset As ComboBox
    Friend WithEvents lblDataset As Label
    Friend WithEvents summaryPanel As FlowLayoutPanel
    Friend WithEvents cardAttendanceTotal As Panel
    Friend WithEvents lblAttendanceTotalValue As Label
    Friend WithEvents lblAttendanceTotalTitle As Label
    Friend WithEvents cardAttendancePresent As Panel
    Friend WithEvents lblAttendancePresentValue As Label
    Friend WithEvents lblAttendancePresentTitle As Label
    Friend WithEvents cardLeavePending As Panel
    Friend WithEvents lblLeavePendingValue As Label
    Friend WithEvents lblLeavePendingTitle As Label
    Friend WithEvents cardLeaveApproved As Panel
    Friend WithEvents lblLeaveApprovedValue As Label
    Friend WithEvents lblLeaveApprovedTitle As Label
    Friend WithEvents gridReport As DataGridView
    Friend WithEvents actionPanel As Panel
    Friend WithEvents lblReportStatus As Label
    Friend WithEvents reportBindingSource As BindingSource
End Class
