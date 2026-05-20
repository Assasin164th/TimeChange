Public Class Ведомость_продаж
    Private Sub SalesRegisterBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles SalesRegisterBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.SalesRegisterBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.TravelAgencyDataSet)

    End Sub

    Private Sub Ведомость_продаж_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: данная строка кода позволяет загрузить данные в таблицу "TravelAgencyDataSet.Hotels". При необходимости она может быть перемещена или удалена.
        Me.HotelsTableAdapter.Fill(Me.TravelAgencyDataSet.Hotels)
        'TODO: данная строка кода позволяет загрузить данные в таблицу "TravelAgencyDataSet.TourGroups". При необходимости она может быть перемещена или удалена.
        Me.TourGroupsTableAdapter.Fill(Me.TravelAgencyDataSet.TourGroups)
        'TODO: данная строка кода позволяет загрузить данные в таблицу "TravelAgencyDataSet.SalesRegister". При необходимости она может быть перемещена или удалена.
        Me.SalesRegisterTableAdapter.Fill(Me.TravelAgencyDataSet.SalesRegister)

    End Sub
End Class