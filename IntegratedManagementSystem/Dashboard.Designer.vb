<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dashboard))
        Me.lblDashboardTitle = New System.Windows.Forms.Label()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.btnStudentLoan = New System.Windows.Forms.Button()
        Me.btnHospitalBilling = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblDashboardTitle
        '
        Me.lblDashboardTitle.AutoSize = True
        Me.lblDashboardTitle.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDashboardTitle.ForeColor = System.Drawing.Color.White
        Me.lblDashboardTitle.Location = New System.Drawing.Point(33, 21)
        Me.lblDashboardTitle.Name = "lblDashboardTitle"
        Me.lblDashboardTitle.Size = New System.Drawing.Size(590, 38)
        Me.lblDashboardTitle.TabIndex = 0
        Me.lblDashboardTitle.Text = "Integrated Management System Dashboard"
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.MidnightBlue
        Me.pnlHeader.Controls.Add(Me.lblDashboardTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(882, 80)
        Me.pnlHeader.TabIndex = 4
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.White
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogout.Image = Global.IntegratedManagementSystem.My.Resources.Resources.icons8_logout_64
        Me.btnLogout.Location = New System.Drawing.Point(144, 292)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(300, 60)
        Me.btnLogout.TabIndex = 3
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'btnStudentLoan
        '
        Me.btnStudentLoan.BackColor = System.Drawing.Color.White
        Me.btnStudentLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStudentLoan.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStudentLoan.Image = Global.IntegratedManagementSystem.My.Resources.Resources.icons8_student_loan_50
        Me.btnStudentLoan.Location = New System.Drawing.Point(144, 200)
        Me.btnStudentLoan.Name = "btnStudentLoan"
        Me.btnStudentLoan.Size = New System.Drawing.Size(300, 60)
        Me.btnStudentLoan.TabIndex = 2
        Me.btnStudentLoan.Text = "Student Loan Module"
        Me.btnStudentLoan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnStudentLoan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnStudentLoan.UseVisualStyleBackColor = False
        '
        'btnHospitalBilling
        '
        Me.btnHospitalBilling.BackColor = System.Drawing.Color.White
        Me.btnHospitalBilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHospitalBilling.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHospitalBilling.Image = Global.IntegratedManagementSystem.My.Resources.Resources.icons8_hospital_48
        Me.btnHospitalBilling.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnHospitalBilling.Location = New System.Drawing.Point(144, 113)
        Me.btnHospitalBilling.Name = "btnHospitalBilling"
        Me.btnHospitalBilling.Size = New System.Drawing.Size(300, 60)
        Me.btnHospitalBilling.TabIndex = 1
        Me.btnHospitalBilling.Text = "Hospital Billing Module"
        Me.btnHospitalBilling.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnHospitalBilling.UseVisualStyleBackColor = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(314, 437)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(231, 17)
        Me.Label6.TabIndex = 22
        Me.Label6.Text = "Integrated Management System © 2026"
        '
        'Dashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(882, 453)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.btnLogout)
        Me.Controls.Add(Me.btnStudentLoan)
        Me.Controls.Add(Me.btnHospitalBilling)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimizeBox = False
        Me.Name = "Dashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "System Dashboard"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblDashboardTitle As Label
    Friend WithEvents btnHospitalBilling As Button
    Friend WithEvents btnStudentLoan As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents Label6 As Label
End Class
