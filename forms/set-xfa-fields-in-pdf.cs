// Set XFA Fields in PDF
//
// Loads a PDF document, assigns values to XFA form fields using the indexer syntax, and saves the
// updated file as xfa_set.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "xfa_set.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set values for XFA fields using the indexer assignment syntax
            // The indexer works with XfaField objects; assigning a string sets the field value.
            doc.Form.XFA["FirstName"] = "John";
            doc.Form.XFA["LastName"] = "Doe";
            doc.Form.XFA["Email"] = "john.doe@example.com";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"XFA fields set and saved to '{outputPath}'.");
    }
}
