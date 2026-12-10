// Change PDF Line Width from 1pt to 3pt
//
// Shows how to load a PDF, iterate through each page's content operators, locate SetLineWidth
// operators and set their width to 3 points, then save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs ZUGFeRD operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Iterate through all pages (Aspose.Pdf uses 1‑based indexing)
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    // Iterate through the content operators of the page
                    for (int j = 0; j < page.Contents.Count; j++)
                    {
                        // Use var to avoid referencing the non‑existent Operator type directly
                        var op = page.Contents[j];

                        // Identify SetLineWidth operators and change the width to 3 points
                        if (op is SetLineWidth setWidth)
                        {
                            setWidth.Width = 3; // new line width in points
                        }
                    }
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Line widths updated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
