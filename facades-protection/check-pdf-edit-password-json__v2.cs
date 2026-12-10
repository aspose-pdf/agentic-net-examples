// Check PDF for Edit Password and Write JSON Message
//
// Shows how to bind a PDF with PdfFileInfo, detect if an edit password is required, and output a
// JSON file containing a notification message.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string jsonPath = "output.json";

        // Verify the PDF file exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind PdfFileInfo to the PDF document
        PdfFileInfo pdfInfo = new PdfFileInfo();
        pdfInfo.BindPdf(pdfPath);

        // Check if the document requires an edit password
        if (pdfInfo.HasEditPassword)
        {
            // Create a simple JSON object with the required message
            var messageObject = new { Message = "Edit password required" };
            string json = JsonSerializer.Serialize(messageObject);

            // Write the JSON to the output file
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"JSON written to '{jsonPath}'.");
        }
        else
        {
            Console.WriteLine("PDF does not require an edit password.");
        }
    }
}