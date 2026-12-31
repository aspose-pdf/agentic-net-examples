// Extract PDF Text to a TXT File with PdfExtractor
//
// Shows how to use Aspose.Pdf.Facades.PdfExtractor to extract all textual content from a PDF
// document and write it to a plain text file.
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
        const string outputTxtPath = "Document.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // PdfExtractor implements IDisposable, so wrap it in a using block.
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the source PDF document.
            extractor.BindPdf(inputPdfPath);

            // Extract all textual content from the PDF.
            extractor.ExtractText();

            // Get the extracted text via a stream (GetText has no parameter‑less overload).
            string allText;
            using (MemoryStream textStream = new MemoryStream())
            {
                extractor.GetText(textStream); // writes text to the stream
                // Reset position to read from the beginning.
                textStream.Position = 0;
                using (StreamReader reader = new StreamReader(textStream, Encoding.UTF8))
                {
                    allText = reader.ReadToEnd();
                }
            }

            // Write the text to a .txt file.
            File.WriteAllText(outputTxtPath, allText);
        }

        Console.WriteLine($"Text extracted to '{outputTxtPath}'.");
    }
}
