// Delete Page 6 and Retrieve New Page 6 Dimensions
//
// The example loads a PDF, removes the original sixth page, then obtains the width and height of
// the new sixth page (formerly page 7) and writes those dimensions to a text file.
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
        const string outputPath = "NewPage6Size.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least six pages before deletion
                if (doc.Pages.Count < 6)
                {
                    Console.Error.WriteLine("Document contains fewer than 6 pages.");
                    return;
                }

                // Delete the original page 6 (1‑based indexing)
                doc.Pages.Delete(6);

                // After deletion, the new page 6 is the former page 7
                if (doc.Pages.Count < 6)
                {
                    Console.Error.WriteLine("Document contains fewer than 6 pages after deletion.");
                    return;
                }

                // Retrieve dimensions of the new page 6
                Page pageSix = doc.Pages[6];
                double width = pageSix.PageInfo.Width;
                double height = pageSix.PageInfo.Height;

                // Write dimensions to a text file
                string text = $"Width: {width}{Environment.NewLine}Height: {height}";
                File.WriteAllText(outputPath, text);
                Console.WriteLine($"Page 6 dimensions saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}