<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HospitalBilling
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(HospitalBilling))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtPatientName = New System.Windows.Forms.TextBox()
        Me.cboWard = New System.Windows.Forms.ComboBox()
        Me.txtDays = New System.Windows.Forms.TextBox()
        Me.chkLab = New System.Windows.Forms.CheckBox()
        Me.chkXray = New System.Windows.Forms.CheckBox()
        Me.chkSurgery = New System.Windows.Forms.CheckBox()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.lblSubtotal = New System.Windows.Forms.Label()
        Me.lblVAT = New System.Windows.Forms.Label()
        Me.lblFinalBill = New System.Windows.Forms.Label()
        Me.lblSubtotalValue = New System.Windows.Forms.Label()
        Me.lblVATValue = New System.Windows.Forms.Label()
        Me.lblFinalValue = New System.Windows.Forms.Label()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(114, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(327, 38)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Hospital Billing Module"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(74, 106)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(123, 23)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Patient Name :"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(75, 144)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(99, 23)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Ward Type :"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(75, 186)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(131, 23)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Days Admitted :"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(75, 242)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(162, 23)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Additional Services :"
        '
        'txtPatientName
        '
        Me.txtPatientName.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPatientName.Location = New System.Drawing.Point(221, 105)
        Me.txtPatientName.Name = "txtPatientName"
        Me.txtPatientName.Size = New System.Drawing.Size(220, 30)
        Me.txtPatientName.TabIndex = 5
        '
        'cboWard
        '
        Me.cboWard.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboWard.FormattingEnabled = True
        Me.cboWard.Items.AddRange(New Object() {"General Ward", "Semi-Private", "Private"})
        Me.cboWard.Location = New System.Drawing.Point(221, 141)
        Me.cboWard.Name = "cboWard"
        Me.cboWard.Size = New System.Drawing.Size(220, 31)
        Me.cboWard.TabIndex = 6
        '
        'txtDays
        '
        Me.txtDays.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDays.Location = New System.Drawing.Point(221, 178)
        Me.txtDays.Name = "txtDays"
        Me.txtDays.Size = New System.Drawing.Size(100, 30)
        Me.txtDays.TabIndex = 7
        '
        'chkLab
        '
        Me.chkLab.AutoSize = True
        Me.chkLab.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkLab.Location = New System.Drawing.Point(79, 268)
        Me.chkLab.Name = "chkLab"
        Me.chkLab.Size = New System.Drawing.Size(193, 24)
        Me.chkLab.TabIndex = 8
        Me.chkLab.Text = "Laboratory Test (150)"
        Me.chkLab.UseVisualStyleBackColor = True
        '
        'chkXray
        '
        Me.chkXray.AutoSize = True
        Me.chkXray.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkXray.Location = New System.Drawing.Point(79, 289)
        Me.chkXray.Name = "chkXray"
        Me.chkXray.Size = New System.Drawing.Size(118, 27)
        Me.chkXray.TabIndex = 9
        Me.chkXray.Text = "X-Ray (100)"
        Me.chkXray.UseVisualStyleBackColor = True
        '
        'chkSurgery
        '
        Me.chkSurgery.AutoSize = True
        Me.chkSurgery.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkSurgery.Location = New System.Drawing.Point(79, 313)
        Me.chkSurgery.Name = "chkSurgery"
        Me.chkSurgery.Size = New System.Drawing.Size(141, 27)
        Me.chkSurgery.TabIndex = 10
        Me.chkSurgery.Text = "Surgery (1000)"
        Me.chkSurgery.UseVisualStyleBackColor = True
        '
        'btnCalculate
        '
        Me.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCalculate.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCalculate.ForeColor = System.Drawing.Color.Green
        Me.btnCalculate.Location = New System.Drawing.Point(281, 349)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(160, 40)
        Me.btnCalculate.TabIndex = 11
        Me.btnCalculate.Text = "Calculate Bill"
        Me.btnCalculate.UseVisualStyleBackColor = True
        '
        'lblSubtotal
        '
        Me.lblSubtotal.AutoSize = True
        Me.lblSubtotal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtotal.Location = New System.Drawing.Point(148, 391)
        Me.lblSubtotal.Name = "lblSubtotal"
        Me.lblSubtotal.Size = New System.Drawing.Size(72, 20)
        Me.lblSubtotal.TabIndex = 12
        Me.lblSubtotal.Text = "Subtotal :"
        '
        'lblVAT
        '
        Me.lblVAT.AutoSize = True
        Me.lblVAT.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVAT.Location = New System.Drawing.Point(137, 425)
        Me.lblVAT.Name = "lblVAT"
        Me.lblVAT.Size = New System.Drawing.Size(83, 20)
        Me.lblVAT.TabIndex = 13
        Me.lblVAT.Text = "VAT (12%) :"
        '
        'lblFinalBill
        '
        Me.lblFinalBill.AutoSize = True
        Me.lblFinalBill.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFinalBill.Location = New System.Drawing.Point(148, 458)
        Me.lblFinalBill.Name = "lblFinalBill"
        Me.lblFinalBill.Size = New System.Drawing.Size(72, 20)
        Me.lblFinalBill.TabIndex = 14
        Me.lblFinalBill.Text = "Final Bill :"
        '
        'lblSubtotalValue
        '
        Me.lblSubtotalValue.AutoSize = True
        Me.lblSubtotalValue.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtotalValue.Location = New System.Drawing.Point(233, 391)
        Me.lblSubtotalValue.Name = "lblSubtotalValue"
        Me.lblSubtotalValue.Size = New System.Drawing.Size(17, 20)
        Me.lblSubtotalValue.TabIndex = 15
        Me.lblSubtotalValue.Text = "0"
        '
        'lblVATValue
        '
        Me.lblVATValue.AutoSize = True
        Me.lblVATValue.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVATValue.Location = New System.Drawing.Point(233, 425)
        Me.lblVATValue.Name = "lblVATValue"
        Me.lblVATValue.Size = New System.Drawing.Size(17, 20)
        Me.lblVATValue.TabIndex = 16
        Me.lblVATValue.Text = "0"
        '
        'lblFinalValue
        '
        Me.lblFinalValue.AutoSize = True
        Me.lblFinalValue.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFinalValue.ForeColor = System.Drawing.Color.Red
        Me.lblFinalValue.Location = New System.Drawing.Point(233, 458)
        Me.lblFinalValue.Name = "lblFinalValue"
        Me.lblFinalValue.Size = New System.Drawing.Size(17, 20)
        Me.lblFinalValue.TabIndex = 17
        Me.lblFinalValue.Text = "0"
        '
        'btnBack
        '
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBack.ForeColor = System.Drawing.Color.DarkBlue
        Me.btnBack.Location = New System.Drawing.Point(595, 439)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(120, 35)
        Me.btnBack.TabIndex = 19
        Me.btnBack.Text = "BACK"
        Me.btnBack.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.MidnightBlue
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(882, 80)
        Me.Panel1.TabIndex = 20
        '
        'btnReset
        '
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReset.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.ForeColor = System.Drawing.Color.Gray
        Me.btnReset.Location = New System.Drawing.Point(595, 395)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(120, 35)
        Me.btnReset.TabIndex = 18
        Me.btnReset.Text = "RESET"
        Me.btnReset.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(288, 486)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(231, 17)
        Me.Label6.TabIndex = 21
        Me.Label6.Text = "Integrated Management System © 2026"
        '
        'HospitalBilling
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(882, 503)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.lblFinalValue)
        Me.Controls.Add(Me.lblVATValue)
        Me.Controls.Add(Me.lblSubtotalValue)
        Me.Controls.Add(Me.lblFinalBill)
        Me.Controls.Add(Me.lblVAT)
        Me.Controls.Add(Me.lblSubtotal)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.chkSurgery)
        Me.Controls.Add(Me.chkXray)
        Me.Controls.Add(Me.chkLab)
        Me.Controls.Add(Me.txtDays)
        Me.Controls.Add(Me.cboWard)
        Me.Controls.Add(Me.txtPatientName)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimizeBox = False
        Me.Name = "HospitalBilling"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Hospital Billing System"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtPatientName As TextBox
    Friend WithEvents cboWard As ComboBox
    Friend WithEvents txtDays As TextBox
    Friend WithEvents chkLab As CheckBox
    Friend WithEvents chkXray As CheckBox
    Friend WithEvents chkSurgery As CheckBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents lblSubtotal As Label
    Friend WithEvents lblVAT As Label
    Friend WithEvents lblFinalBill As Label
    Friend WithEvents lblSubtotalValue As Label
    Friend WithEvents lblVATValue As Label
    Friend WithEvents lblFinalValue As Label
    Friend WithEvents btnReset As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label6 As Label
End Class
