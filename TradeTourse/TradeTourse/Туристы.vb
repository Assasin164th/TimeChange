Public Class Туристы
    Private Sub TouristsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TouristsBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TouristsBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.TravelAgencyDataSet)

    End Sub

    Private Sub Туристы_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: данная строка кода позволяет загрузить данные в таблицу "TravelAgencyDataSet.Tourists". При необходимости она может быть перемещена или удалена.
        Me.TouristsTableAdapter.Fill(Me.TravelAgencyDataSet.Tourists)

    End Sub

    Private Sub FullNameLabel_Click(sender As Object, e As EventArgs)

    End Sub
End Class