// Fill PDF Form from DataTable using AutoFiller and MemoryStream
//
// Demonstrates how to bind a PDF template from a MemoryStream, import a matching DataTable, fill
// the form fields with AutoFiller, and save the result to another MemoryStream and a local file.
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
        // Paths for the template PDF and the final output PDF
        const string templatePath = "template.pdf";
        const string outputPath   = "filled.pdf";

        // Ensure the template file exists
        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"Template not found: {templatePath}");
            return;
        }

        // Load the template PDF into a MemoryStream
        using (MemoryStream templateStream = new MemoryStream(File.ReadAllBytes(templatePath)))
        {
            // -------------------------------------------------
            // Create a synthetic DataTable that matches the form fields
            // -------------------------------------------------
            DataTable data = new DataTable();
            data.Columns.Add("Name", typeof(string));
            data.Columns.Add("Date", typeof(string));
            DataRow row = data.NewRow();
            row["Name"] = "John Doe";
            row["Date"] = DateTime.Today.ToShortDateString();
            data.Rows.Add(row);

            // -------------------------------------------------
            // Use AutoFiller to populate the PDF form with the DataTable
            // -------------------------------------------------
            using (AutoFiller filler = new AutoFiller())
            {
                // Bind the PDF (the stream must be positioned at the beginning)
                templateStream.Position = 0;
                filler.BindPdf(templateStream);

                // Import the DataTable – column names must match the PDF field PartialName
                filler.ImportDataTable(data);

                // Save the filled PDF into an output MemoryStream
                using (MemoryStream outputStream = new MemoryStream())
                {
                    filler.Save(outputStream);
                    // Ensure all data is flushed
                    outputStream.Position = 0;
                    File.WriteAllBytes(outputPath, outputStream.ToArray());
                    Console.WriteLine($"Filled PDF saved to '{outputPath}'.");
                }

                // Close the filler (disposes the bound document)
                filler.Close();
            }
        }
    }
}
