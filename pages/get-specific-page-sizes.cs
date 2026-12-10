// Get Specific PDF Page Sizes
//
// Loads a PDF, extracts the width and height of pages 5 and 7, and writes the dimensions to a text
// file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core Aspose.Pdf namespace

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "SelectedPagesSizes.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing (pages[1] is the first page)
            // Retrieve dimensions of page 5
            Page page5 = doc.Pages[5];
            double width5  = page5.PageInfo.Width;
            double height5 = page5.PageInfo.Height;

            // Retrieve dimensions of page 7
            Page page7 = doc.Pages[7];
            double width7  = page7.PageInfo.Width;
            double height7 = page7.PageInfo.Height;

            // Prepare the output text
            string output = $"Page 5: Width = {width5} pt, Height = {height5} pt{Environment.NewLine}" +
                            $"Page 7: Width = {width7} pt, Height = {height7} pt";

            // Write the dimensions to the text file
            File.WriteAllText(outputTxtPath, output);
        }

        Console.WriteLine($"Page dimensions written to '{outputTxtPath}'.");
    }
}