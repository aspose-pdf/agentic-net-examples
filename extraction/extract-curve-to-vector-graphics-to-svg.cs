// Export CurveTo Vector Graphics from PDF Page to SVG
//
// Loads a PDF, extracts only the CurveTo operators from page 27, and saves the resulting vector
// graphics as an SVG file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputSvg = "curves_page27.svg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document srcDoc = new Document(inputPath))
        {
            // Verify that page 27 exists (Aspose.Pdf uses 1‑based indexing)
            if (srcDoc.Pages.Count < 27)
            {
                Console.Error.WriteLine("The PDF has fewer than 27 pages.");
                return;
            }

            Page srcPage = srcDoc.Pages[27];

            // Create a new PDF that will contain only CurveTo operators
            using (Document curveDoc = new Document())
            {
                // Add a blank page to the new document (same size as source page for safety)
                Page curvePage = curveDoc.Pages.Add();
                curvePage.PageInfo = srcPage.PageInfo; // copy page size/info

                // Iterate over the content operators of the source page
                foreach (Operator op in srcPage.Contents)
                {
                    // Keep only CurveTo operators
                    if (op is CurveTo)
                    {
                        // Add the matching operator to the new page's content stream
                        curvePage.Contents.Add(op);
                    }
                }

                // Save the filtered page as SVG
                SvgSaveOptions svgOptions = new SvgSaveOptions();
                curveDoc.Save(outputSvg, svgOptions);
            }
        }

        Console.WriteLine($"CurveTo elements from page 27 have been exported to '{outputSvg}'.");
    }
}
