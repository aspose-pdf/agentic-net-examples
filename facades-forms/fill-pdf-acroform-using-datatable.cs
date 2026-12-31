// Rename DataTable Columns to Match AcroForm Fields and Fill PDF
//
// Demonstrates how to rename a DataTable's columns to exactly match the case‑sensitive field names
// of an AcroForm PDF, import the table with AutoFiller, and save the filled document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Data;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths to the AcroForm template and the output PDF
        const string templatePath = "template.pdf";
        const string outputPath   = "filled.pdf";

        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"Template not found: {templatePath}");
            return;
        }

        // --------------------------------------------------------------------
        // 1. Create a DataTable with source column names (could be any names)
        // --------------------------------------------------------------------
        DataTable sourceTable = new DataTable();
        sourceTable.Columns.Add("First"); // original column name
        sourceTable.Columns.Add("Last");  // original column name
        sourceTable.Rows.Add("John", "Doe");

        // ---------------------------------------------------------------
        // 2. Rename columns to EXACTLY match the AcroForm field names.
        //    Field names are case‑sensitive, e.g. "FirstName" and "LastName".
        // ---------------------------------------------------------------
        sourceTable.Columns["First"].ColumnName = "FirstName";
        sourceTable.Columns["Last"].ColumnName  = "LastName";

        // ---------------------------------------------------------------
        // 3. Use AutoFiller (Aspose.Pdf.Facades) to bind the template,
        //    import the DataTable, and save the filled PDF.
        // ---------------------------------------------------------------
        AutoFiller filler = new AutoFiller();
        filler.BindPdf(templatePath);          // load the AcroForm template
        filler.ImportDataTable(sourceTable);   // map DataTable columns to form fields
        filler.Save(outputPath);               // write the result

        // If AutoFiller implements IDisposable, dispose it explicitly.
        if (filler is IDisposable disposable) disposable.Dispose();

        Console.WriteLine($"Form filled and saved to '{outputPath}'.");
    }
}