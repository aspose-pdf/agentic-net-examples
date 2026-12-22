// Extract PDF Text in Pure Mode and Remove Line Breaks
//
// Loads a PDF, extracts text from each page using TextDevice in Pure formatting mode, removes all
// line‑break characters, and writes the cleaned text to a UTF‑8 file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text;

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

        var allText = new StringBuilder();

        // Load PDF inside a using block for deterministic disposal
        using (var doc = new Document(inputPdf))
        {
            // Iterate pages using 1‑based indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Set up TextDevice with Pure formatting mode
                var opts = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
                using (var ms = new MemoryStream())
                {
                    // Correct usage: TextDevice is constructed with options only,
                    // then Process is called with the page and the output stream.
                    var td = new TextDevice(opts);
                    td.Process(page, ms);
                    string pageText = Encoding.UTF8.GetString(ms.ToArray());
                    allText.Append(pageText);
                }
            }
        }

        // Remove all line‑break characters (convert StringBuilder to string first)
        string cleaned = allText
            .ToString()
            .Replace("\r\n", string.Empty)
            .Replace("\n", string.Empty)
            .Replace("\r", string.Empty);

        // Write the cleaned text to the output file
        File.WriteAllText(outputTxt, cleaned, Encoding.UTF8);
        Console.WriteLine($"Cleaned text written to '{outputTxt}'.");
    }
}
