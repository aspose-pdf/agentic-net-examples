// Apply Scaling Transform to PDF Pages and Export Matrix to CSV
//
// The example loads a PDF, saves the graphics state, applies a scaling matrix to each page using
// ConcatenateMatrix, restores the state, and records the matrix parameters to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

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
        const string csvPath = "scaling_matrix.csv";
        const double scaleX = 1.5; // horizontal scaling factor
        const double scaleY = 2.0; // vertical scaling factor

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open CSV for writing matrix data
        using (StreamWriter csvWriter = new StreamWriter(csvPath, false))
        {
            csvWriter.WriteLine("Page,ScaleX,ScaleY,ShearX,ShearY,TransX,TransY");

            // Load PDF document
            using (Document doc = new Document(inputPath))
            {
                // Iterate pages (1‑based indexing)
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    // Save current graphics state (GSave)
                    page.Contents.Add(new GSave());

                    // Create scaling matrix and apply it (ConcatenateMatrix)
                    Matrix scaleMatrix = new Matrix(scaleX, 0, 0, scaleY, 0, 0);
                    page.Contents.Add(new ConcatenateMatrix(scaleMatrix.A, scaleMatrix.B, scaleMatrix.C, scaleMatrix.D, scaleMatrix.E, scaleMatrix.F));

                    // Record matrix values to CSV
                    csvWriter.WriteLine($"{i},{scaleMatrix.A},{scaleMatrix.D},{scaleMatrix.B},{scaleMatrix.C},{scaleMatrix.E},{scaleMatrix.F}");

                    // Restore graphics state (GRestore)
                    page.Contents.Add(new GRestore());
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"Processing completed. Modified PDF saved to '{outputPath}'. Matrix data saved to '{csvPath}'.");
    }
}
