// Extract Text from PDF to TXT using PdfExtractor
//
// Demonstrates loading a PDF with Aspose.Pdf.Facades.PdfExtractor, extracting its text, and saving
// the result to a .txt file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "output.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // PdfExtractor implements IDisposable, so wrap it in a using block
            using (PdfExtractor extractor = new PdfExtractor())
            {
                // Load the PDF document
                extractor.BindPdf(inputPdf);

                // Extract text from the entire document
                extractor.ExtractText();

                // Get the extracted text via a stream (GetText has no parameter‑less overload)
                string text;
                using (MemoryStream ms = new MemoryStream())
                {
                    extractor.GetText(ms); // writes text into the stream
                    ms.Position = 0;       // rewind for reading
                    using (StreamReader reader = new StreamReader(ms))
                    {
                        text = reader.ReadToEnd();
                    }
                }

                // Write the text to a .txt file
                File.WriteAllText(outputTxt, text);
            }

            Console.WriteLine($"Text successfully extracted to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
