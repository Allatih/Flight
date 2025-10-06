using FlightClasses;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using static FlightClasses.Receipts;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Program
{
    class Program
    {
        private readonly List<Actions> _action;
        static void Main(string[] args)
        {
            ExcelPackage.License.SetNonCommercialOrganization("My Noncommercial organization");

            Console.Write("Enter Name file: ");
            string? NameFile = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(NameFile))
            {
                Console.WriteLine("Имя файла не может быть пустым.");
                return;
            }

            var List = new ControlList();

            Console.WriteLine("\n Сколько поступлений?");
            int.TryParse(Console.ReadLine(), out int NumberOfReceips);
            for (int i = 0; i < NumberOfReceips; i++)
            {
                Console.WriteLine($"\n ===Ввод поступлений: {i + 1} из {NumberOfReceips}===");

                Console.Write("Введите дату: ");
                DateTime.TryParse(Console.ReadLine(), out DateTime data1);

                Console.Write("Введите Количество средств: ");
                int.TryParse(Console.ReadLine(), out int quantityMoney1);

                Console.Write("Введите название денежной еденицы: ");
                string? currently1 = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(currently1))
                {
                    Console.WriteLine("Название денежной единицы не может быть пустым.");
                    continue;
                }

                var newReceipts = new Receipts(NameFile, data1, quantityMoney1, currently1);
                List.AddReceipts(newReceipts);
            }
            Console.WriteLine("\n====================================");

            Console.WriteLine("\n====================================");

            string directoryPath = @"C:\Users\Allarih\Desktop";
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
            string filePath = Path.Combine(directoryPath, $"packege_{NameFile}.xlsx");
            FileInfo file = new FileInfo(filePath);

            try
            {
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    ExcelWorksheet sheet;

                    if (package.Workbook.Worksheets.Count == 0)
                        sheet = package.Workbook.Worksheets.Add("Лист1");
                    else
                        sheet = package.Workbook.Worksheets[0];
                    sheet.Cells[1, 1].Value = "Поступления";
                    sheet.Cells[2, 1].Value = "Дата";
                    sheet.Cells[2, 2].Value = "Количество средств";
                    sheet.Cells[2, 3].Value = "Денежная единица";
                    sheet.Cells["A1:C1"].Style.Font.Bold = true;
                    var receipts = List.GetReceipts();

                    int row = 3;
                    foreach (var receipt in receipts)
                    {
                        sheet.Cells[row, 1].Value = receipt.Date;
                        sheet.Cells[row, 2].Value = receipt.QuantityMoney;
                        sheet.Cells[row, 3].Value = receipt.Currency;
                        row++;
                    }
                    package.Save();
                }
                Console.WriteLine($"Файл успешно сохранён по пути: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении файла: {ex.Message}");
            }
        }
    }
}