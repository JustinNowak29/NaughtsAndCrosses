Imports System
Imports System.Data.Common
Imports System.Runtime.CompilerServices
Imports System.Threading

Module Program
    Sub Main()

        Dim Running As Boolean = True
        Dim GameTable(3, 3) As String

        'Initialising Players
        Dim Computer As String = "Computer"
        Console.Write("Enter Player 1 Name: ")
        Dim Player1 As String = Console.ReadLine()
        Console.Write("Enter Player 2 Name: ")
        Dim Player2 As String = Console.ReadLine()
        Console.WriteLine(“Hello " & Player1 & " and " & Player2 & ", I am the Noughts & Crosses Program!”)
        Thread.Sleep(1500) 'Pause for 1.5 seconds

        'Menu Interface
        Dim Choice As String
        While Running
            Console.Clear()
            Console.Write("Options: " & Environment.NewLine &
                      "1. Play Game" & Environment.NewLine &
                      "2. Play Computer" & Environment.NewLine &
                      "3. Exit: " & Environment.NewLine &
                      "Enter Choice: ")
            Choice = Console.ReadLine()
            Select Case Choice
                Case "1"
                    Console.WriteLine("Starting 2 Player Game...")
                    Thread.Sleep(1000)
                    PlayGame(GameTable, Player1, Player2)
                Case "2"
                    Console.WriteLine("Starting Game Against Computer...")
                    Thread.Sleep(1000)
                    PlayGame(GameTable, Player1, Computer)
                Case "3"
                    Console.WriteLine("Exiting Program. Goodbye!")
                    Thread.Sleep(1000)
                    Running = False
                Case Else
                    Console.WriteLine("Invalid Choice. Please Try Again.")
                    Thread.Sleep(1000)
            End Select
        End While
    End Sub

    Sub InitTable(ByRef Gametable(,))
        For x As Integer = 1 To 3
            For y As Integer = 1 To 3
                Gametable(x, y) = "-"
            Next
        Next
    End Sub

    Sub PlayGame(ByRef GameTable(,) As String, ByVal Player1 As String, ByVal Player2 As String)

        InitTable(GameTable)
        Console.Clear()
        Dim Player1Symbol As Char
        Dim Player2Symbol As Char
        Dim CurrentPosition As New List(Of Integer)
        Dim GameRunning As Boolean = True
        Dim GameTurns As Integer = 0

        'Call PickSymbols Subroutine to assign symbols
        PickSymbols(Player1Symbol, Player2Symbol)

        'Displays chosen symbols
        Console.WriteLine("Player 1 Symbol (" & Player1 & "): " & Player1Symbol)
        Console.WriteLine("Player 2 Symbol (" & Player2 & "): " & Player2Symbol)
        Console.Write("Press Enter to continue...")
        Console.ReadLine()

        'Display Initial Game Table, Clears above to keep it looking nice
        Console.Clear()
        DisplayTable(GameTable)
        Console.WriteLine("Here is the Game Table...")
        Thread.Sleep(1000)
        Console.Write("Ready to play? (Press enter to continue): ")
        Console.ReadLine()

        'Game beings, asks for coordinates
        While GameRunning
            GameTurns += 1
            If GameTurns > 9 Then
                Console.WriteLine("Draw! Better luck next time...")
                GameRunning = False
            ElseIf GameTurns Mod 2 <> 0 Then 'If the game turns is odd, Player 1 is next to play
                PlaceSymbol(Player1Symbol, GameTable, CurrentPosition)
                Console.Clear()
                CheckForWin(GameTable, Player1Symbol, GameRunning, CurrentPosition, Player1, Player2)
            ElseIf GameTurns Mod 2 = 0 Then 'If the game turns is even, Player 2 is next to play
                If Player2 = "Computer" Then 'If Computer, make randomly generated moves
                    ComputerPlace(Player2Symbol, GameTable, CurrentPosition)
                Else 'If normal player, then make them manually place symbol
                    PlaceSymbol(Player2Symbol, GameTable, CurrentPosition)
                End If
                Console.Clear()
                    CheckForWin(GameTable, Player2Symbol, GameRunning, CurrentPosition, Player1, Player2)
                End If
        End While

        Thread.Sleep(1500)

    End Sub

    Sub PickSymbols(ByRef Player1Symbol As Char, ByRef Player2Symbol As Char)
        Dim SymbolChoice As String

        'Validation Loop
        While Not (SymbolChoice = "X" Or SymbolChoice = "O")

            'Prompt Player 1 to choose symbol, Player 2 will get other symbol
            Console.Write("Enter the symbol Player1 will use (X or O): ")
            SymbolChoice = Console.ReadLine().ToUpper()

            If SymbolChoice = "X" Then
                Player1Symbol = "X"c 'c denotes type Char
                Player2Symbol = "O"c
            ElseIf SymbolChoice = "O" Then
                Player1Symbol = "O"
                Player2Symbol = "X"c
            Else
                Console.WriteLine("Invalid choice. Please choose X or O.")
            End If
        End While
    End Sub

    Sub DisplayTable(ByRef GameTable(,) As String)

        'Displays Game Table, including headers
        Console.WriteLine("    1 | 2 | 3 | ")
        For x As Integer = 1 To 3
            Console.Write(x & " | ")
            For y As Integer = 1 To 3
                Console.Write(GameTable(x, y) & " | ")
            Next
            Console.WriteLine()
        Next
    End Sub

    Sub PlaceSymbol(ByVal Symbol As Char, ByRef GameTable(,) As String, ByRef CurrentPosition As List(Of Integer))

        Dim ColumnIndex As String = ""
        Dim RowIndex As String = ""
        Dim ValidValues = {"1", "2", "3"}

        Console.Clear()

        'Validates the Row and Column Input
        While True
            DisplayTable(GameTable)

            Console.WriteLine("It's " & Symbol & "'s turn! ")
            Console.Write("Enter the row number you want to mark: ")
            RowIndex = CInt(Console.ReadLine())
            Console.Write("Enter the column number you want to mark: ")
            ColumnIndex = CInt(Console.ReadLine())

            If Not (ValidValues.Contains(RowIndex)) Then
                Console.WriteLine("Row out of range! Please try Again")
                Thread.Sleep(1000)
                Console.Clear()
            ElseIf Not (ValidValues.Contains(ColumnIndex)) Then
                Console.WriteLine("Column out of range! Please try Again")
                Thread.Sleep(1000)
                Console.Clear()
            ElseIf GameTable(RowIndex, ColumnIndex) <> "-" Then
                Console.WriteLine("Co-Ordniate Taken! Please try Again")
                Thread.Sleep(1000)
                Console.Clear()
            Else
                Exit While
            End If
        End While

        GameTable(RowIndex, ColumnIndex) = Symbol 'Rewrites coordinate in table with symbol

        CurrentPosition.Add(RowIndex)
        CurrentPosition.Add(ColumnIndex)

        Console.Clear()
        DisplayTable(GameTable)
        Thread.Sleep(1500)
    End Sub

    Sub ComputerPlace(ByVal Symbol As Char, ByRef GameTable(,) As String, ByRef CurrentPosition As List(Of Integer))

        DisplayTable(GameTable)
        Console.WriteLine("Computer Thinking...")
        Thread.Sleep(1000)

        Dim Rnd As New Random()
        Dim RandomRow As String
        Dim RandomCol As String
        While True
            RandomRow = Rnd.Next(1, 4)
            RandomCol = Rnd.Next(1, 4)
            If GameTable(RandomRow, RandomCol) = "-" Then
                Exit While
            End If
        End While

        GameTable(RandomRow, RandomCol) = Symbol 'Rewrites coordinate in table with symbol

        CurrentPosition.Add(RandomRow)
        CurrentPosition.Add(RandomCol)

        Console.Clear()
        DisplayTable(GameTable)
        Thread.Sleep(1500)


    End Sub

    Sub CheckForWin(ByVal GameTable(,) As String, ByVal Symbol As Char,
                    ByRef GameRunning As Boolean, ByRef CurrentPosition As List(Of Integer),
                    ByVal Player1 As String, ByVal Player2 As String)

        Dim RowCombo As Integer = 0
        Dim ColumnCombo As Integer = 0
        Dim LeadingDgnlCombo As Integer = 0
        Dim FollowingDnglCombo As Integer = 0
        'Checks if the row from the current position is filled
        For Row As Integer = 1 To 3
            If GameTable(CurrentPosition(0), Row) = Symbol Then
                RowCombo += 1
            End If
        Next
        'Checks if the column from the current position is filled
        For Column As Integer = 1 To 3
            If GameTable(Column, CurrentPosition(1)) = Symbol Then
                ColumnCombo += 1
            End If
        Next
        'Check if leading diagonal from the current position is filled
        For Leading As Integer = 1 To 3
            If GameTable(Leading, Leading) = Symbol Then
                LeadingDgnlCombo += 1
            End If
        Next
        'Check if following diagonal from the current position is filled
        For Following As Integer = 1 To 3
            If GameTable(Following, 4 - Following) = Symbol Then
                FollowingDnglCombo += 1
            End If
        Next
        'If any combo goes up to 3, player wins
        If RowCombo = 3 Or ColumnCombo = 3 Or LeadingDgnlCombo = 3 Or FollowingDnglCombo = 3 Then
            GameRunning = False
            If Symbol = "X" Then
                Console.WriteLine(Player1 & " has won the game!")
            ElseIf Symbol = "O" Then
                Console.WriteLine(Player2 & " has won the game!")
            End If
        End If
        CurrentPosition.Clear()

    End Sub

End Module
