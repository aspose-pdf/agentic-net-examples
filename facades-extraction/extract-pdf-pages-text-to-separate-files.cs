// Extract Text from Each PDF Page to Separate Files
//
// Shows how to use Aspose.Pdf.Facades.PdfExtractor to iterate over PDF pages, extract the text of
// each page, and save it to sequential Page_{index}.txt files.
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
        const string outputDir = "ExtractedText";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // PdfExtractor implements IDisposable, so wrap it in a using block
            using (PdfExtractor extractor = new PdfExtractor())
            {
                // Load the PDF document
                extractor.BindPdf(inputPdf);

                // Prepare the extractor to retrieve text
                extractor.ExtractText();

                int pageIndex = 1;
                // Iterate over each page that contains text
                while (extractor.HasNextPageText())
                {
                    // Extract the text of the current page into a memory stream
                    using (MemoryStream textStream = new MemoryStream())
                    {
                        // GetNextPageText writes the page text to the provided stream
                        extractor.GetNextPageText(textStream);
                        textStream.Position = 0;
                        using (StreamReader reader = new StreamReader(textStream))
                        {
                            string pageText = reader.ReadToEnd();

                            // Define the output file name for this page
                            string outPath = Path.Combine(outputDir, $"Page_{pageIndex}.txt");

                            // Write the extracted text to the file
                            File.WriteAllText(outPath, pageText);

                            Console.WriteLine($"Saved page {pageIndex} text to {outPath}");
                        }
                    }
                    pageIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
