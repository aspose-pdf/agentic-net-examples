// Detect Text Presence in PDF Using PdfExtractor
//
// Loads a PDF, extracts its text with Aspose.Pdf.Facades.PdfExtractor, determines if any text
// exists, and writes the result to a text file.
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
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "result.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // PdfExtractor implements IDisposable, so wrap it in a using block.
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the PDF document to the extractor.
            extractor.BindPdf(inputPdfPath);

            // Extract text from the document.
            extractor.ExtractText();

            // Get the extracted text via a stream (GetText has no parameter‑less overload).
            string extractedText;
            using (MemoryStream textStream = new MemoryStream())
            {
                extractor.GetText(textStream); // write text to the stream
                textStream.Position = 0;       // rewind for reading
                using (StreamReader reader = new StreamReader(textStream, Encoding.UTF8))
                {
                    extractedText = reader.ReadToEnd();
                }
            }

            // Determine whether any text was found.
            bool containsText = !string.IsNullOrWhiteSpace(extractedText);

            // Write the result to a text file.
            string result = $"Contains text: {(containsText ? "Yes" : "No")}";
            File.WriteAllText(outputTxtPath, result);

            Console.WriteLine($"Analysis complete. Result written to '{outputTxtPath}'.");
        }
    }
}
