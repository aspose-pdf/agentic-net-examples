// Add Expiry JavaScript to PDF to Auto-Close After Date
//
// Demonstrates loading a PDF with Aspose.Pdf, attaching a JavaScript OpenAction that closes the
// document after a specified expiry date, and saving the modified file.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        // Expiry date after which the document should close
        DateTime expiryDate = new DateTime(2025, 12, 31);

        // JavaScript that checks the current date and closes the PDF if past expiry
        string expiryScript = $"if (new Date() > new Date('{expiryDate:yyyy-MM-dd}')) app.execMenuItem('Close');";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, assign the expiry script as the OpenAction, and save
        using (Document doc = new Document(inputPath))
        {
            doc.OpenAction = new JavascriptAction(expiryScript);
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with expiry script to '{outputPath}'.");
    }
}
