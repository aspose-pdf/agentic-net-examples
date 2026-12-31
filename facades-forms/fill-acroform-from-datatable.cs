// Fill PDF AcroForm from DataTable using AutoFiller
//
// Demonstrates how to bind an AcroForm PDF template, populate its fields from a synthetic DataTable
// with AutoFiller, and save the result via a MemoryStream to a file.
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
        // Paths to the template and the output PDF
        const string templatePath = "template.pdf";
        const string outputPath   = "filled.pdf";

        // Verify that the template file exists
        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"Template not found: {templatePath}");
            return;
        }

        // Create a synthetic DataTable with column names matching the AcroForm field names
        DataTable data = new DataTable();
        data.Columns.Add("FirstName");
        data.Columns.Add("LastName");
        data.Columns.Add("Email");

        // Add a single row of sample data
        DataRow row = data.NewRow();
        row["FirstName"] = "John";
        row["LastName"]  = "Doe";
        row["Email"]     = "john.doe@example.com";
        data.Rows.Add(row);

        // Use AutoFiller to bind the PDF template, import the DataTable, and save to a MemoryStream
        using (AutoFiller filler = new AutoFiller())
        {
            filler.BindPdf(templatePath);          // Load the AcroForm template
            filler.ImportDataTable(data);          // Populate fields from the DataTable

            using (MemoryStream ms = new MemoryStream())
            {
                filler.Save(ms);                  // Save the filled PDF into the stream
                ms.Position = 0;                  // Reset stream position before reading

                // Write the PDF bytes from the MemoryStream to the output file
                File.WriteAllBytes(outputPath, ms.ToArray());
            }
        }

        Console.WriteLine($"Form filled and saved to '{outputPath}'.");
    }
}
