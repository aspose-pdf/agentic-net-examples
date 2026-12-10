// Delete Page 13 and Retrieve New Page Size
//
// The example loads a PDF, removes the original thirteenth page, then obtains the width and height
// of the new page 13 (originally page 14) and writes the dimensions to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputTxt = "NewPage13Size.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF with deterministic disposal
        using (Document pdf = new Document(inputPath))
        {
            // Verify the document has at least 13 pages before deletion
            if (pdf.Pages.Count < 13)
            {
                Console.Error.WriteLine("Document has fewer than 13 pages.");
                return;
            }

            // Delete the original page 13 (Aspose.Pdf uses 1‑based indexing)
            pdf.Pages.Delete(13);

            // Ensure a new page 13 exists after deletion
            if (pdf.Pages.Count < 13)
            {
                Console.Error.WriteLine("Document has fewer than 13 pages after deletion.");
                return;
            }

            // Retrieve dimensions of the new page 13 (originally page 14)
            Page page13 = pdf.Pages[13];
            double width = page13.PageInfo.Width;
            double height = page13.PageInfo.Height;

            // Save dimensions to a text file
            string content = $"Width: {width}{Environment.NewLine}Height: {height}";
            File.WriteAllText(outputTxt, content);
        }

        Console.WriteLine($"Page 13 dimensions saved to '{outputTxt}'.");
    }
}