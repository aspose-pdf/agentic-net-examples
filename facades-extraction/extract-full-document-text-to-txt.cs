// Extract Full Document Text to File using PdfExtractor
//
// Shows how to use Aspose.Pdf.Facades.PdfExtractor to extract all text from a PDF document and save
// it directly to a UTF‑8 text file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "FullDocumentExport.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfExtractor implements IDisposable, so wrap it in a using block
            using (PdfExtractor extractor = new PdfExtractor())
            {
                // Load the PDF document
                extractor.BindPdf(inputPath);

                // Extract text from the entire document
                extractor.ExtractText();

                // Get the extracted text via a stream (GetText has no parameter‑less overload)
                string text;
                using (MemoryStream ms = new MemoryStream())
                {
                    extractor.GetText(ms); // writes text to the stream
                    ms.Position = 0;       // rewind for reading
                    using (StreamReader reader = new StreamReader(ms, Encoding.UTF8))
                    {
                        text = reader.ReadToEnd();
                    }
                }

                // Write the text directly to the output file
                File.WriteAllText(outputPath, text, Encoding.UTF8);
            }

            Console.WriteLine($"Full document text saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
