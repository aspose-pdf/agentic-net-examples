// Fill PDF AcroForm from DataTable with Date and Decimal Formatting
//
// Demonstrates how to prepare a DataTable with explicitly formatted string values (date and
// decimal) and use Aspose.Pdf.Facades.AutoFiller to map those values to AcroForm fields, then save
// the filled PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Data;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "form.pdf";
        const string outputPdf = "filled_form.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        // -------------------------------------------------
        // Prepare a DataTable with string values that have
        // explicit date and decimal formatting.
        // -------------------------------------------------
        DataTable data = new DataTable();
        data.Columns.Add("Name",      typeof(string));
        data.Columns.Add("BirthDate", typeof(string)); // formatted as yyyy-MM-dd
        data.Columns.Add("Amount",    typeof(string)); // formatted with two decimals

        // Sample data row
        string name      = "John Doe";
        string birthDate = DateTime.Now.AddYears(-30).ToString("yyyy-MM-dd"); // explicit date format
        decimal amount   = 12345.6789m;
        string amountStr = amount.ToString("F2"); // two decimal places

        data.Rows.Add(name, birthDate, amountStr);

        // -------------------------------------------------
        // Fill the AcroForm fields using AutoFiller.
        // -------------------------------------------------
        AutoFiller filler = new AutoFiller();
        try
        {
            filler.BindPdf(inputPdf);          // load the PDF with the form
            filler.ImportDataTable(data);      // map column names to field names
            filler.Save(outputPdf);            // save the filled PDF
        }
        finally
        {
            // AutoFiller may implement IDisposable; dispose safely if it does.
            (filler as IDisposable)?.Dispose();
        }

        Console.WriteLine($"Form filled and saved to '{outputPdf}'.");
    }
}