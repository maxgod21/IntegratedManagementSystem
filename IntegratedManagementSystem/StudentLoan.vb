Public Class StudentLoan

    '=========================================
    ' Check Eligibility Button
    ' Determines if student qualifies for loan
    '=========================================
    Private Sub btnCheckEligibility_Click(sender As Object, e As EventArgs) Handles btnCheckEligibility.Click

        Dim gpa As Double
        Dim income As Double

        'Convert input values from textboxes
        gpa = Val(txtGPA.Text)
        income = Val(txtIncome.Text)

        'Check eligibility conditions
        'GPA must be ≥ 2.5 AND income < 40000
        If gpa >= 2.5 And income < 40000 Then

            'Student qualifies for loan
            MessageBox.Show("Student Eligible")

            'Enable repayment calculation button
            btnCalculateRepayment.Enabled = True

        Else

            'Student does not qualify
            MessageBox.Show("Loan Application Rejected")

            'Disable repayment button
            btnCalculateRepayment.Enabled = False

        End If

    End Sub


    '=========================================
    ' Calculate Repayment Button
    ' Uses amortization formula to compute loan
    '=========================================
    Private Sub btnCalculateRepayment_Click(sender As Object, e As EventArgs) Handles btnCalculateRepayment.Click

        Dim P As Double 'Loan amount (Principal)
        Dim r As Double 'Monthly interest rate
        Dim n As Integer 'Number of months
        Dim M As Double 'Monthly payment
        Dim total As Double 'Total repayment

        'Get loan amount from textbox
        P = Val(txtLoanAmount.Text)

        'Set interest rate and duration
        r = 0.08 / 12   '8% annual divided by 12 months
        n = 60          '5 years = 60 months

        'Amortization formula:
        'M = P * r(1+r)^n / ((1+r)^n - 1)
        M = (P * r * (1 + r) ^ n) / ((1 + r) ^ n - 1)

        'Calculate total repayment
        total = M * n

        'Display results with formatting
        lblMonthlyPayment.Text = "GH₵ " & M.ToString("N2")
        lblTotalPayment.Text = "GH₵ " & total.ToString("N2")

    End Sub


    '=========================================
    ' Reset Button - Clears all inputs and outputs
    '=========================================
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click

        'Clear input fields
        txtStudentName.Clear()
        txtGPA.Clear()
        txtIncome.Clear()
        txtLoanAmount.Clear()

        'Reset output labels
        lblMonthlyPayment.Text = "0"
        lblTotalPayment.Text = "0"

        'Disable repayment button until eligibility is checked again
        btnCalculateRepayment.Enabled = False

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
    ' Form Load Event
    '=========================================
    Private Sub StudentLoan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Set focus to first input field
        txtStudentName.Focus()

    End Sub

End Class