// Extract Text from PDF and Write Length to File
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting all text using TextAbsorber, measuring the
// extracted text size via a MemoryStream, and saving the length and content to a UTF‑8 text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFile = "result.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF and extract all text using TextAbsorber
        using (Document doc = new Document(inputPdf))
        {
            TextAbsorber absorber = new TextAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
            doc.Pages.Accept(absorber);
            string extractedText = absorber.Text ?? string.Empty;

            // Write extracted text into a MemoryStream
            byte[] textBytes = Encoding.UTF8.GetBytes(extractedText);
            using (MemoryStream ms = new MemoryStream())
            {
                ms.Write(textBytes, 0, textBytes.Length);
                ms.Flush();

                // Check the length of the MemoryStream (in bytes)
                long length = ms.Length;

                // Prepare result content
                string result = $"Extracted text length (bytes): {length}{Environment.NewLine}" +
                                $"Extracted text:{Environment.NewLine}{extractedText}";

                // Write the result to a plain text file
                File.WriteAllText(outputFile, result, Encoding.UTF8);
            }
        }

        Console.WriteLine($"Result written to {outputFile}");
    }
}