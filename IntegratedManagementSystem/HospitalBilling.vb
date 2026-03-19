Public Class HospitalBilling

    '=========================================
    ' Calculate Button - Handles billing logic
    '=========================================
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        'Check if required fields are empty
        If txtPatientName.Text = "" Or txtDays.Text = "" Or cboWard.Text = "" Then
            MessageBox.Show("Please fill all required fields")
            Exit Sub
        End If

        'Declare variables for calculations
        Dim days As Integer
        Dim wardRate As Integer
        Dim wardCharges As Double
        Dim treatment As Double = 0
        Dim subtotal As Double
        Dim vat As Double
        Dim finalBill As Double

        'Convert number of days from textbox input
        days = Val(txtDays.Text)

        'Determine Ward Rate based on selection
        If cboWard.Text = "General Ward" Then
            wardRate = 200
        ElseIf cboWard.Text = "Semi-Private" Then
            wardRate = 350
        ElseIf cboWard.Text = "Private" Then
            wardRate = 500
        End If

        'Calculate ward charges
        wardCharges = wardRate * days

        'Calculate cost of selected optional services
        If chkLab.Checked Then
            treatment += 150
        End If

        If chkXray.Checked Then
            treatment += 100
        End If

        If chkSurgery.Checked Then
            treatment += 1000
        End If

        'Compute subtotal, VAT, and final bill
        subtotal = wardCharges + treatment
        vat = subtotal * 0.12
        finalBill = subtotal + vat

        'Display results with currency formatting (GH₵)
        lblSubtotalValue.Text = "GH₵ " & subtotal.ToString("N2")
        lblVATValue.Text = "GH₵ " & vat.ToString("N2")
        lblFinalValue.Text = "GH₵ " & finalBill.ToString("N2")

        'Check for premium billing category
        If finalBill > 5000 Then
            MessageBox.Show("Premium Billing Category")
        End If

        '=========================================
        ' Generate Professional Bill Summary
        '=========================================
        Dim summary As String

        summary = "HOSPITAL BILL SUMMARY" & vbNewLine &
                  "-----------------------------" & vbNewLine &
                  "Patient Name: " & txtPatientName.Text & vbNewLine &
                  "Ward Type: " & cboWard.Text & vbNewLine &
                  "Days Admitted: " & txtDays.Text & vbNewLine & vbNewLine &
                  "Subtotal: GH₵ " & subtotal.ToString("N2") & vbNewLine &
                  "VAT (12%): GH₵ " & vat.ToString("N2") & vbNewLine &
                  "Final Bill: GH₵ " & finalBill.ToString("N2")

        'Display summary in a message box
        MessageBox.Show(summary, "Billing Summary")

    End Sub


    '=========================================
    ' Reset Button - Clears all inputs and outputs
    '=========================================
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click

        'Clear input fields
        txtPatientName.Clear()
        txtDays.Clear()

        'Reset combo box selection
        cboWard.SelectedIndex = -1

        'Uncheck all optional services
        chkLab.Checked = False
        chkXray.Checked = False
        chkSurgery.Checked = False

        'Reset output labels
        lblSubtotalValue.Text = "0"
        lblVATValue.Text = "0"
        lblFinalValue.Text = "0"

    End Sub


    '=========================================
    ' Back Button - Returns to Dashboard
    '=========================================
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        'Open Dashboard and close current form
        Dashboard.Show()
        Me.Close()

    End Sub


    '=========================================
    ' Input Validation - Allow only numbers in Days field
    '=========================================
    Private Sub txtDays_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDays.KeyPress

        'Allow only digits and backspace
        If Not Char.IsDigit(e.KeyChar) And e.KeyChar <> Chr(8) Then
            e.Handled = True
        End If

    End Sub


    '=========================================
    ' Form Load Event
    '=========================================
    Private Sub HospitalBilling_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Set focus to patient name field when form opens
        txtPatientName.Focus()

    End Sub

End Class