// Fill PDF Form from DataTable Using AutoFiller
//
// Shows how to bind a local AcroForm PDF template, import a synthetic DataTable whose column names
// match the form fields, and save the filled PDF using Aspose.Pdf's AutoFiller.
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
        const string templatePath = "template.pdf";
        const string outputPath   = "filled.pdf";

        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"Template not found: {templatePath}");
            return;
        }

        // Create a synthetic DataTable whose column names match the AcroForm field names
        DataTable data = new DataTable();
        data.Columns.Add("FirstName", typeof(string));
        data.Columns.Add("LastName",  typeof(string));
        data.Columns.Add("Email",     typeof(string));

        // Populate the table with a single row of sample data
        DataRow row = data.NewRow();
        row["FirstName"] = "John";
        row["LastName"]  = "Doe";
        row["Email"]     = "john.doe@example.com";
        data.Rows.Add(row);

        // AutoFiller handles the PDF form filling
        using (AutoFiller filler = new AutoFiller())
        {
            // Bind the PDF template – use the overload that accepts a file path (or a stream that stays open)
            filler.BindPdf(templatePath);

            // Import the DataTable; each column name must match a field PartialName in the PDF
            filler.ImportDataTable(data);

            // Save the filled PDF to a file
            filler.Save(outputPath);
        }

        Console.WriteLine($"Filled PDF saved to '{outputPath}'.");
    }
}
