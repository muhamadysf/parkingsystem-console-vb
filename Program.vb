Imports System
Imports System.Linq
Imports System.Collections.Generic

Module Program

    Class Vehicle
        Public Property Plate As String
        Public Property Color As String
        Public Property Type As String
        Public Property Slot As Integer
    End Class

    Dim parkingLotSize As Integer = 0
    Dim parkedVehicles As New List(Of Vehicle)


    Sub Main()
        While True
            Dim input As String = Console.ReadLine()
            If String.IsNullOrWhiteSpace(input) Then Continue While

            Dim parts = input.Split(" "c)
            Dim command = parts(0).Trim().ToLower()

            Select Case command
                Case "create_parking_lot"
                    If parts.Length < 2 Then
                        Console.WriteLine("Usage: create_parking_lot <jumlah_slot>")
                    Else
                        parkingLotSize = Integer.Parse(parts(1))
                        parkedVehicles.Clear()
                        Console.WriteLine($"Created a parking lot with {parkingLotSize} slots")
                    End If

                Case "park"
                    If parkingLotSize = 0 Then
                        Console.WriteLine("Parking lot not created yet")
                    ElseIf parts.Length < 4 Then
                        Console.WriteLine("Usage: park <NoPol> <Warna> <Tipe>")
                    Else
                        ParkVehicle(parts(1), parts(2), parts(3))
                    End If

                Case "leave"
                    If parts.Length < 2 Then
                        Console.WriteLine("Usage: leave <slot>")
                    Else
                        LeaveSlot(Integer.Parse(parts(1)))
                    End If

                Case "status"
                    PrintStatus()

                Case "type_of_vehicles"
                    If parts.Length < 2 Then
                        Console.WriteLine("Usage: type_of_vehicles <Mobil/Motor>")
                    Else
                        CountType(parts(1))
                    End If

                Case "registration_numbers_for_vehicles_with_ood_plate"
                    PrintOddPlates(True)

                Case "registration_numbers_for_vehicles_with_event_plate"
                    PrintOddPlates(False)

                Case "registration_numbers_for_vehicles_with_colour"
                    If parts.Length < 2 Then
                        Console.WriteLine("Usage: registration_numbers_for_vehicles_with_colour <warna>")
                    Else
                        PrintByColor(parts(1))
                    End If

                Case "slot_numbers_for_vehicles_with_colour"
                    If parts.Length < 2 Then
                        Console.WriteLine("Usage: slot_numbers_for_vehicles_with_colour <warna>")
                    Else
                        PrintSlotByColor(parts(1))
                    End If

                Case "slot_number_for_registration_number"
                    If parts.Length < 2 Then
                        Console.WriteLine("Usage: slot_number_for_registration_number <nopol>")
                    Else
                        PrintSlotByPlate(parts(1))
                    End If

                Case "exit"
                    Exit While

                Case Else
                    Console.WriteLine("Perintah tidak dikenal.")
            End Select
        End While
    End Sub

    Sub ParkVehicle(plate As String, color As String, vtype As String)
        If parkedVehicles.Count >= parkingLotSize Then
            Console.WriteLine("Sorry, parking lot is full")
            Return
        End If

        If Not (vtype.Equals("Mobil", StringComparison.OrdinalIgnoreCase) OrElse vtype.Equals("Motor", StringComparison.OrdinalIgnoreCase)) Then
            Console.WriteLine("Jenis kendaraan tidak diizinkan!")
            Return
        End If


        Dim occupiedSlots = parkedVehicles.Select(Function(v) v.Slot).ToList()
        Dim slotNumber As Integer = Enumerable.Range(1, parkingLotSize).Except(occupiedSlots).First()

        parkedVehicles.Add(New Vehicle With {
            .Plate = plate,
            .Color = color,
            .Type = vtype,
            .Slot = slotNumber
        })

        Console.WriteLine($"Allocated slot number: {slotNumber}")
    End Sub

    Sub LeaveSlot(slotNumber As Integer)
        Dim vehicle = parkedVehicles.FirstOrDefault(Function(v) v.Slot = slotNumber)
        If vehicle Is Nothing Then
            Console.WriteLine($"Slot number {slotNumber} is already empty")
        Else
            parkedVehicles.Remove(vehicle)
            Console.WriteLine($"Slot number {slotNumber} is free")
        End If
    End Sub

    Sub PrintStatus()
        Console.WriteLine("Slot No. Type Registration No Colour")
        For Each v In parkedVehicles.OrderBy(Function(x) x.Slot)
            Console.WriteLine($"{v.Slot} {v.Plate} {v.Type} {v.Color}")
        Next
    End Sub

    Sub CountType(vtype As String)
        Dim count = System.Linq.Enumerable.Count(parkedVehicles, Function(v) v.Type.Equals(vtype, StringComparison.OrdinalIgnoreCase))
        Console.WriteLine(count)
    End Sub

    Sub PrintOddPlates(isOdd As Boolean)
        Dim filtered = parkedVehicles.Where(Function(v)
                                                Dim digits = New String(v.Plate.Where(AddressOf Char.IsDigit).ToArray())
                                                If digits.Length = 0 Then Return False
                                                Dim lastDigit = Integer.Parse(digits.Last())
                                                Return (lastDigit Mod 2 <> 0) = isOdd
                                            End Function).Select(Function(v) v.Plate).ToList()

        If filtered.Any() Then
            Console.WriteLine(String.Join(", ", filtered))
        Else
            Console.WriteLine("Not found")
        End If
    End Sub

    Sub PrintByColor(color As String)
        Dim result = parkedVehicles.Where(Function(v) v.Color.Equals(color, StringComparison.OrdinalIgnoreCase)).Select(Function(v) v.Plate)
        If result.Any() Then
            Console.WriteLine(String.Join(", ", result))
        Else
            Console.WriteLine("Not found")
        End If
    End Sub

    Sub PrintSlotByColor(color As String)
        Dim result = parkedVehicles.Where(Function(v) v.Color.Equals(color, StringComparison.OrdinalIgnoreCase)).Select(Function(v) v.Slot)
        If result.Any() Then
            Console.WriteLine(String.Join(", ", result))
        Else
            Console.WriteLine("Not found")
        End If
    End Sub

    Sub PrintSlotByPlate(plate As String)
        Dim vehicle = parkedVehicles.FirstOrDefault(Function(v) v.Plate.Equals(plate, StringComparison.OrdinalIgnoreCase))
        If vehicle IsNot Nothing Then
            Console.WriteLine(vehicle.Slot)
        Else
            Console.WriteLine("Not found")
        End If

    End Sub
End Module