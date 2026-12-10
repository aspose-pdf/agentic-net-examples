// Add Empty Page and Convert PDF to Version 1.7
//
// Loads an existing PDF, converts it to PDF 1.7, appends an empty page, and saves the result using
// a memory stream to a file.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF
        using (Document doc = new Document(inputPath))
        {
            // Convert the document to PDF version 1.7 (Document.Version is read‑only)
            string logPath = Path.GetTempFileName();
            doc.Convert(logPath, PdfFormat.v_1_7, ConvertErrorAction.Delete);

            // Add an empty page at the end of the document
            doc.Pages.Add();

            // Save the document to a memory stream (defaults to PDF output)
            using (MemoryStream ms = new MemoryStream())
            {
                doc.Save(ms);
                // Persist the stream to a file
                File.WriteAllBytes(outputPath, ms.ToArray());
            }
        }

        Console.WriteLine($"PDF saved to '{outputPath}' with an added empty page.");
    }
}
