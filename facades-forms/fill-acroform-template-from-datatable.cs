// Fill AcroForm Template from DataTable and Combine Pages
//
// Demonstrates loading a PDF AcroForm template, populating its fields from a DataTable with
// case‑matching column names, and merging each filled page into a single combined PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Data;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Paths for the template and the final combined PDF
        const string templatePath = "template.pdf";
        const string outputPath   = "filled_combined.pdf";

        // Verify that the template exists
        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"Template not found: {templatePath}");
            return;
        }

        // Create a synthetic DataTable with column names that exactly match the AcroForm field names
        DataTable data = new DataTable();
        data.Columns.Add("FirstName");
        data.Columns.Add("LastName");
        data.Columns.Add("Email");

        // Add sample rows
        data.Rows.Add("John",  "Doe",   "john.doe@example.com");
        data.Rows.Add("Jane",  "Smith", "jane.smith@example.com");
        data.Rows.Add("Bob",   "Brown", "bob.brown@example.com");

        // Result document – start empty
        Document resultDoc = new Document();
        // Remove the default blank page that a new Document contains
        resultDoc.Pages.Clear();

        // Process each DataRow: clone the template, fill its fields, and append the page to the result
        foreach (DataRow row in data.Rows)
        {
            // Load a fresh copy of the template for the current row
            Document pageDoc = new Document(templatePath);

            // Fill all fields whose names match the column names (case‑sensitive)
            foreach (DataColumn col in data.Columns)
            {
                // Find the field with the exact name
                var textField = pageDoc.Form?.Fields?.FirstOrDefault(f => f.FullName == col.ColumnName) as TextBoxField;
                if (textField != null)
                {
                    textField.Value = row[col].ToString();
                }
                else
                {
                    // If the field is not a TextBoxField (e.g., a checkbox) you could add additional handling here.
                    // For this example we simply ignore missing fields.
                }
            }

            // Append the filled page to the combined document
            resultDoc.Pages.Add(pageDoc.Pages[1]);
        }

        // Save the combined PDF
        resultDoc.Save(outputPath);
        Console.WriteLine($"Combined PDF saved to '{outputPath}'.");
    }
}
