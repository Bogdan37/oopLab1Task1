using Antlr4.Runtime;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Compatibility;
using System.Linq;
using System;
using System.Collections.Generic;
using Grid = Microsoft.Maui.Controls.Grid;

namespace MyExcelMAUIApp
{
    public partial class MainPage : ContentPage
    {
        const int CountColumn = 20;
        const int CountRow = 50;
        public MainPage()
        {
            InitializeComponent();
            CreateGrid();
        }

        private void CreateGrid()
        {
            AddColumnsAndColumnLabels();
            AddRowsAndCellEntries();
        }

        private void AddColumnsAndColumnLabels()
        {
            for(int col = 1; col < CountColumn + 1; col++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition());
                if(col > 0)
                {
                    var label = new Label
                    {
                        Text = GetColumnName(col),
                        VerticalOptions = LayoutOptions.Center,
                        HorizontalOptions = LayoutOptions.Center
                    };
                    Grid.SetRow(label, 0);
                    Grid.SetColumn(label, col);
                    grid.Children.Add(label);
                }
            }
        }

        // Таблиця значень комірок
        Dictionary<string, Cell> cellData = new Dictionary<string, Cell>();
        private bool isFormulaMode = false;

        private string GetCellName(int row, int col)
        {
            string colName = GetColumnName(col + 1);
            string rowName = (row + 1).ToString();
            return colName + rowName; // Наприклад: A1, B3
        }




        private void AddRowsAndCellEntries()
        {
            for (int row = 0; row < CountRow; row++)
            {
                grid.RowDefinitions.Add(new RowDefinition());
                var label = new Label
                {
                    Text = (row + 1).ToString(),
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                };
                Grid.SetRow(label, row + 1);
                Grid.SetColumn(label, 0);
                grid.Children.Add(label);
                for(int col = 0; col < CountColumn; col++)
                {
                    var entry = new Entry
                    {
                        Text = "",
                        VerticalOptions = LayoutOptions.Center,
                        HorizontalOptions = LayoutOptions.Center
                    };
                    entry.Unfocused += Entry_Unfocused;
                    Grid.SetRow(entry, row + 1);
                    Grid.SetColumn(entry, col + 1);
                    grid.Children.Add(entry);
                }
            }
        }

        private string GetColumnName(int colIndex)
        {
            int dividend = colIndex;
            string columnName = string.Empty;
            while (dividend > 0)
            {
                int modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }
            return columnName;
        }


        private void Entry_Unfocused(object sender, FocusEventArgs e)
        {
            var entry = (Entry)sender;
            int row = Grid.GetRow(entry) - 1;
            int col = Grid.GetColumn(entry) - 1;
            string cellName = GetCellName(row, col);

            // 1. Отримуємо або створюємо комірку в нашій моделі
            if (!cellData.ContainsKey(cellName))
            {
                cellData[cellName] = new Cell();
            }

            // 2. ЗБЕРІГАЄМО ФОРМУЛУ
            cellData[cellName].Formula = entry.Text?.Trim() ?? "";

            // 3. Запускаємо повний перерахунок ВСІЄЇ таблиці
            //    Це позбавляє нас "магічної кнопки"
            RecalculateAllCells();
        }

        private void RecalculateAllCells()
        {
            // Використовуємо фіксовану кількість ітерацій для надійності
            const int maxIterations = 10;

            // Створюємо "знімок" значень
            var currentValues = cellData.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Value);

            for (int i = 0; i < maxIterations; i++)
            {
                foreach (var cellEntry in cellData)
                {
                    string cellName = cellEntry.Key;
                    Cell cell = cellEntry.Value;

                    if (string.IsNullOrEmpty(cell.Formula))
                    {
                        cell.Value = 0.0;
                        cell.Error = null;
                    }
                    else
                    {
                        
                        string formulaToEvaluate = cell.Formula;

                        
                        if (formulaToEvaluate.StartsWith("="))
                        {
                            formulaToEvaluate = formulaToEvaluate.Substring(1);
                        }

                    
                        try
                        {
                            cell.Value = Calculator.Evaluate(formulaToEvaluate, currentValues);
                            cell.Error = null; 
                        }
                        catch (Exception) 
                        {
                            cell.Value = 0.0;
                            cell.Error = "#ERROR!"; 
                        }
                    }
                    
                    currentValues[cellName] = cell.Value;
                }
            }

            
            UpdateGridUI();
        }

     

        private void UpdateGridUI()
        {
            try
            {
                
                foreach (var entry in grid.Children.OfType<Entry>())
                {
                    int row = Grid.GetRow(entry) - 1;
                    int col = Grid.GetColumn(entry) - 1;
                    if (row < 0 || col < 0) continue; 

                    string cellName = GetCellName(row, col);

                    if (cellData.TryGetValue(cellName, out Cell cell))
                    {
                        if (isFormulaMode)
                        {
                           
                            entry.Text = cell.Formula ?? "";
                        }
                        else
                        {
                           
                            if (cell.Error != null)
                            {
                                entry.Text = cell.Error; 
                            }
                            else
                            {
                                
                                entry.Text = cell.Value.ToString();
                            }
                        }
                    }
                    else
                    {
                        entry.Text = ""; 
                    }
                }
            }
            catch (Exception ex)
            {
                
                DisplayAlert("Помилка в UpdateGridUI", ex.Message, "OK");
            }
        }

        private void ModeToggleButton_Clicked(object sender, EventArgs e)
        {
            isFormulaMode = !isFormulaMode;

           
            ModeToggleButton.Text = isFormulaMode ? "Режим: Формули" : "Режим: Значення";

            
            UpdateGridUI();
        }

        private void CalculateButton_Clicked(object sender, EventArgs e)
        {
            
            RecalculateAllCells(); 
            DisplayAlert("Інфо", "Таблиця перераховується автоматично при зміні комірок.", "OK");
        }
        private async void SaveButton_Clicked(object sender, EventArgs e)
        {
            try
            {
                var filePath = Path.Combine(FileSystem.Current.AppDataDirectory, "table.csv");
                using (var writer = new StreamWriter(filePath, false))
                {
                    for (int row = 0; row < CountRow; row++)
                    {
                        List<string> rowValues = new List<string>();
                        for (int col = 0; col < CountColumn; col++)
                        {
                            string cellName = GetCellName(row, col);

                            
                            if (cellData.TryGetValue(cellName, out Cell cell))
                            {
                                rowValues.Add(cell.Formula ?? "");
                            }
                            else
                            {
                                rowValues.Add("");
                            }
                        }
                        await writer.WriteLineAsync(string.Join(",", rowValues));
                    }
                }
                await DisplayAlert("Збережено", "Таблиця збережена успішно", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Помилка", $"Не вдалося зберегти файл:\n{ex.Message}", "OK");
            }
        }
        private async void ReadButton_Clicked(object sender, EventArgs e)
        {
            var filePath = Path.Combine(FileSystem.Current.AppDataDirectory, "table.csv");
            if (!File.Exists(filePath))
            {
                await DisplayAlert("Помилка", "Файл не знайдено", "OK");
                return;
            }

           
            cellData.Clear();

            using (var reader = new StreamReader(filePath))
            {
                int row = 0;
                while (!reader.EndOfStream && row < CountRow)
                {
                    var line = await reader.ReadLineAsync();
                    var values = line.Split(',');

                    for (int col = 0; col < Math.Min(values.Length, CountColumn); col++)
                    {
                        string cellName = GetCellName(row, col);
                        string formula = values[col];

                        if (!string.IsNullOrEmpty(formula))
                        {
                           
                            cellData[cellName] = new Cell { Formula = formula, IsDirty = true };
                        }
                    }
                    row++;
                }
            }

            
            RecalculateAllCells();

            
        }

        private async void ExitButton_Clicked (object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Підтвердження", "Ви дійсно хочете вийти&", "Так", "Ні");
            if (answer)
            {
                System.Environment.Exit(0);
            }
        }

        private async void HelpButton_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("Довідка", "Лабораторна робота 1. Студента Богдана Мігунова. Варіант 1", "ОК");
        }

        private void DeleteRowButton_Clicked(object sender, EventArgs e)
        {
           
            if (grid.RowDefinitions.Count <= 2)
                return;

            int lastRowIndex = grid.RowDefinitions.Count - 1;

           
            var childrenToRemove = grid.Children
                .OfType<View>()
                .Where(child => Grid.GetRow(child) == lastRowIndex)
                .ToList(); 

            
            foreach (var child in childrenToRemove)
            {
                
                if (child is Entry entry)
                {
                    int col = Grid.GetColumn(entry) - 1;
                    string cellName = GetCellName(lastRowIndex - 1, col); 
                    if (cellData.ContainsKey(cellName))
                    {
                        cellData.Remove(cellName);
                    }
                }

                
                grid.Children.Remove(child);
            }

            
            grid.RowDefinitions.RemoveAt(lastRowIndex);
        }

        private void DeleteColumnButton_Clicked(object sender, EventArgs e)
        {
            
            if (grid.ColumnDefinitions.Count <= 2)
                return;

            int lastColumnIndex = grid.ColumnDefinitions.Count - 1;

            
            var childrenToRemove = grid.Children
                .OfType<View>()
                .Where(child => Grid.GetColumn(child) == lastColumnIndex)
                .ToList(); 

           
            foreach (var child in childrenToRemove) 
            {
              
                if (child is Entry entry)
                {
                    int row = Grid.GetRow(entry) - 1;
                   
                    string cellName = GetCellName(row, lastColumnIndex - 1);
                    if (cellData.ContainsKey(cellName))
                    {
                        cellData.Remove(cellName);
                    }
                }

                
                grid.Children.Remove(child);
            }

            
            grid.ColumnDefinitions.RemoveAt(lastColumnIndex);
        }

        private void AddRowButton_Clicked(object sender, EventArgs e)
        {
            int newRow = grid.RowDefinitions.Count;
            grid.RowDefinitions.Add(new RowDefinition());
            var label = new Label
            {
                Text = newRow.ToString(),
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            };
            Grid.SetRow(label, newRow);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            for (int col = 0; col < CountColumn; col++)
            {
                var entry = new Entry
                {
                    Text = "",
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                };
                entry.Unfocused += Entry_Unfocused;

                Grid.SetRow(entry, newRow);
                Grid.SetColumn(entry, col + 1);
                grid.Children.Add(entry);
            }
        }

        private void AddColumnButton_Clicked(object sender, EventArgs e)
        {
            int newColumn = grid.ColumnDefinitions.Count;
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            var label = new Label
            {
                Text = GetColumnName(newColumn),
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            };
            Grid.SetRow(label, 0);
            Grid.SetColumn(label, newColumn);
            grid.Children.Add(label);

            for(int row = 0; row < CountRow; row++)
            {
                var entry = new Entry
                {
                    Text = "",
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                };

                entry.Unfocused += Entry_Unfocused;
                Grid.SetRow(entry, row + 1);
                Grid.SetColumn(entry, newColumn);
                grid.Children.Add(entry);
            }
        }

        
        }
    }
