// Fill PDF Form from DataTable with Matching Columns
//
// Shows how to retrieve PDF AcroForm field names, match them against a DataTable, filter the table
// to matching columns, and populate the form using AutoFiller.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Data;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "template.pdf";
        const string outputPdf = "filled.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        // Synthetic DataTable with sample columns and data
        DataTable dt = new DataTable();
        dt.Columns.Add("FirstName");
        dt.Columns.Add("LastName");
        dt.Columns.Add("Email");
        dt.Columns.Add("UnusedColumn");
        dt.Rows.Add("John", "Doe", "john.doe@example.com", "Ignore");

        // ------------------------------------------------------------
        // 1. Retrieve the field names defined in the PDF AcroForm
        // ------------------------------------------------------------
        string[] pdfFieldNames;
        using (var formFacade = new Form(inputPdf))
        {
            pdfFieldNames = formFacade.FieldNames;
        }

        // ------------------------------------------------------------
        // 2. Find DataTable columns that match PDF field names
        // ------------------------------------------------------------
        var matchingColumns = dt.Columns.Cast<DataColumn>()
            .Where(col => pdfFieldNames.Contains(col.ColumnName))
            .Select(col => col.ColumnName)
            .ToArray();

        if (matchingColumns.Length == 0)
        {
            Console.WriteLine("No matching fields found between DataTable and PDF form.");
            return;
        }

        // ------------------------------------------------------------
        // 3. Build a filtered DataTable containing only the matching columns
        // ------------------------------------------------------------
        DataTable filtered = new DataTable();
        foreach (string colName in matchingColumns)
            filtered.Columns.Add(colName);

        foreach (DataRow row in dt.Rows)
        {
            DataRow newRow = filtered.NewRow();
            foreach (string colName in matchingColumns)
                newRow[colName] = row[colName];
            filtered.Rows.Add(newRow);
        }

        // ------------------------------------------------------------
        // 4. Fill the PDF using AutoFiller (no FillForm method exists)
        // ------------------------------------------------------------
        using (var filler = new AutoFiller())
        {
            filler.BindPdf(inputPdf);               // bind the template PDF
            filler.ImportDataTable(filtered);       // import the filtered DataTable
            filler.Save(outputPdf);                  // save the filled PDF
            filler.Close();                         // optional – Dispose also calls Close()
        }

        Console.WriteLine($"Filled PDF saved to '{outputPdf}'.");
    }
}
