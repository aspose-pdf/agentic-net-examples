// Scale PDF Pages Using Graphics State Operators
//
// Demonstrates how to load a PDF, apply a graphics state save, scale the page content with a
// ConcatenateMatrix operator, restore the state, and record the scaling factors for each page.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_scaled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // List to keep track of scaling factors applied to each page
        var scalingRecords = new List<(int PageNumber, double ScaleX, double ScaleY)>();

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Define scaling factors (example: 50% scaling)
                double scaleX = 0.5;
                double scaleY = 0.5;

                // Create the graphics state operators (correct class names for current Aspose.Pdf version)
                var gSave = new GSave();
                var concat = new ConcatenateMatrix(scaleX, 0, 0, scaleY, 0, 0);
                var gRestore = new GRestore();

                // Insert operators at the beginning of the content stream:
                // GSave -> ConcatenateMatrix (scale) -> GRestore
                page.Contents.Insert(0, gSave);
                page.Contents.Insert(1, concat);
                page.Contents.Insert(2, gRestore);

                // Record the applied scaling factors
                scalingRecords.Add((i, scaleX, scaleY));
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        // Output the scaling information
        Console.WriteLine("Scaling factors applied:");
        foreach (var record in scalingRecords)
        {
            Console.WriteLine($"Page {record.PageNumber}: ScaleX = {record.ScaleX}, ScaleY = {record.ScaleY}");
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
