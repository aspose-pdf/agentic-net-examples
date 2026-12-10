// Get Last Page Size from PDF and Save to Text File
//
// Loads a PDF with Aspose.Pdf, retrieves the width and height of the last page, and writes those
// dimensions to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "LastPageSize.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Verify that the document contains at least one page
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The PDF contains no pages.");
                return;
            }

            // Aspose.Pdf uses 1‑based page indexing; get the last page
            int lastPageIndex = doc.Pages.Count;
            Page lastPage = doc.Pages[lastPageIndex];

            // Retrieve page dimensions (in points)
            double width = lastPage.PageInfo.Width;
            double height = lastPage.PageInfo.Height;

            // Prepare the output text
            string result = $"Last page size (points): Width = {width}, Height = {height}";

            // Write dimensions to a text file
            File.WriteAllText(outputPath, result);
            Console.WriteLine($"Dimensions saved to {outputPath}");
        }
    }
}