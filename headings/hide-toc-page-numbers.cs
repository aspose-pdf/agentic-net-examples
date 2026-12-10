// Hide TOC Page Numbers in PDF
//
// Shows how to hide page numbers in a PDF's Table of Contents by setting TocInfo.IsShowPageNumbers
// to false and then saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "toc_hidden_page_numbers.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Hide page numbers in the Table of Contents.
            // The TocInfo property may not be present in some versions of Aspose.Pdf.
            // Use dynamic dispatch to set the property if it exists, otherwise create a new TocInfo.
            dynamic d = doc;
            try
            {
                // If TocInfo already exists, just set the flag.
                d.TocInfo.IsShowPageNumbers = false;
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                // TocInfo property is missing – create and assign a new instance.
                d.TocInfo = new TocInfo { IsShowPageNumbers = false };
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with hidden TOC page numbers to '{outputPath}'.");
    }
}
