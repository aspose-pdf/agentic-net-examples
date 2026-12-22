// Extract and Filter Vector Graphics from a PDF Page to SVG
//
// Loads a PDF, extracts XForm vector graphics from page 21, keeps only those taller than 200
// points, and saves the filtered graphics as an SVG file.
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
        const string outputPath = "extracted.svg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load source PDF
        using (Document srcDoc = new Document(inputPath))
        {
            const int targetPageNumber = 21; // 1‑based index
            if (targetPageNumber > srcDoc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {srcDoc.Pages.Count} pages.");
                return;
            }

            Page srcPage = srcDoc.Pages[targetPageNumber];

            // Create a new PDF that will contain only the filtered vector graphics
            using (Document outDoc = new Document())
            {
                // Add a blank page to host the graphics
                Page outPage = outDoc.Pages.Add();

                // Iterate over XForms (vector graphics stored as Form XObjects)
                foreach (XForm form in srcPage.Resources.Forms)
                {
                    // Bounding box of the XForm
                    Rectangle bbox = form.BBox;
                    double height = bbox.URY - bbox.LLY; // height in points

                    // Keep only elements taller than 200 points
                    if (height > 200)
                    {
                        // Register the XForm in the destination page resources
                        outPage.Resources.Forms.Add(form); // assigns a name to the form
                        string formName = form.Name;

                        // Draw the XForm on the page using PDF operators
                        outPage.Contents.Add(new GSave());
                        // Position at (0,0); modify matrix if you need a different location
                        outPage.Contents.Add(new ConcatenateMatrix(1, 0, 0, 1, 0, 0));
                        outPage.Contents.Add(new Do(formName));
                        outPage.Contents.Add(new GRestore());
                    }
                }

                // Save the resulting page as SVG
                SvgSaveOptions svgOpts = new SvgSaveOptions();
                outDoc.Save(outputPath, svgOpts);
            }
        }

        Console.WriteLine($"Filtered vector graphics saved to '{outputPath}'.");
    }
}
