// Extract Full Text from PDF using PdfExtractor
//
// Demonstrates how to bind a PDF file to a PdfExtractor, extract all textual content, and save it
// to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string txtPath = "FullText.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Create the extractor and bind the PDF file
            var extractor = new PdfExtractor();
            extractor.BindPdf(pdfPath);

            // Extract all text from the document
            extractor.ExtractText();

            // Get the extracted text via a stream (GetText has no parameter‑less overload)
            string fullText;
            using (var ms = new MemoryStream())
            {
                extractor.GetText(ms); // writes text into the stream
                ms.Position = 0;       // rewind for reading
                using var reader = new StreamReader(ms, Encoding.UTF8);
                fullText = reader.ReadToEnd();
            }

            // Write the text to the output file
            File.WriteAllText(txtPath, fullText);

            Console.WriteLine($"Text extracted to '{txtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}
