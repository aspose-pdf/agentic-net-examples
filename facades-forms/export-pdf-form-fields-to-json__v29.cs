// Export PDF Form Fields to JSON with Aspose.Pdf.Facades
//
// Demonstrates how to bind a PDF form, import XML data into its fields, and export the populated
// field values to a JSON file using the Aspose.Pdf.Facades.Form class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormH.pdf";
        const string xmlPath = "FormHData.xml";
        const string jsonPath = "FormHData.json";

        // Verify source files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML data file not found: {xmlPath}");
            return;
        }

        // Use the Form facade to bind the PDF, import XML data, and export JSON
        using (Form form = new Form())
        {
            // Bind the PDF document
            form.BindPdf(pdfPath);

            // Import XML data – the method expects a Stream, not a file path
            using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read))
            {
                form.ImportXml(xmlStream);
            }

            // Export the current field values to JSON – also expects a Stream
            using (FileStream jsonStream = new FileStream(jsonPath, FileMode.Create, FileAccess.Write))
            {
                form.ExportJson(jsonStream);
            }
        }

        Console.WriteLine($"Form fields exported to JSON: {jsonPath}");
    }
}
