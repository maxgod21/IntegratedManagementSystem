Public Class Dashboard

    '=========================================
    ' Opens Hospital Billing Module
    '=========================================
    Private Sub btnHospitalBilling_Click(sender As Object, e As EventArgs) Handles btnHospitalBilling.Click

        'Display the Hospital Billing form
        HospitalBilling.Show()

    End Sub


    '=========================================
    ' Opens Student Loan Module
    '=========================================
    Private Sub btnStudentLoan_Click(sender As Object, e As EventArgs) Handles btnStudentLoan.Click

        'Display the Student Loan form
        StudentLoan.Show()

    End Sub


    '=========================================
    ' Logout Button - Returns user to Login Form
    '=========================================
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click

        Dim result As DialogResult

        'Ask user to confirm logout action
        result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo)

        'If user selects Yes, return to login screen
        If result = DialogResult.Yes Then
            LoginForm.Show()
            Me.Close()
        End If

    End Sub


    '=========================================
    ' Form Load Event
    '=========================================
    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'This event runs when the dashboard loads
        'You can add initialization code here if needed

    End Sub

End Class