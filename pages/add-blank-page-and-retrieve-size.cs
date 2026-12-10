// Add Blank Page and Retrieve Its Size
//
// Opens an existing PDF, appends a blank page, reads the page's default width and height, writes
// the dimensions to a text file, and saves the modified PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string sizeFile   = "NewBlankSize.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add a blank page at the end of the document
            Page blankPage = doc.Pages.Add();

            // Retrieve the default size of the newly added page
            double width  = blankPage.PageInfo.Width;
            double height = blankPage.PageInfo.Height;

            // Record the size information to a text file
            string sizeInfo = $"Width: {width}, Height: {height}";
            File.WriteAllText(sizeFile, sizeInfo);

            // Save the modified PDF (optional but typical)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Blank page size written to '{sizeFile}'.");
    }
}