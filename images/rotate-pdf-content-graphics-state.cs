// Rotate PDF Content Using Graphics State and Record Matrix
//
// Demonstrates how to push the graphics state, apply a rotation matrix with ConcatenateMatrix,
// restore the state, and save the modified PDF while recording the matrix to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // GSave, GRestore, ConcatenateMatrix

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "rotated_output.pdf";
        const string jsonPath   = "matrix.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Rotation angle in degrees
        const double angleDeg = 45.0;
        double angleRad = angleDeg * Math.PI / 180.0;
        double cos = Math.Cos(angleRad);
        double sin = Math.Sin(angleRad);

        // PDF rotation matrix: [a b c d e f] where
        // a = cosθ, b = sinθ, c = -sinθ, d = cosθ, e = 0, f = 0
        double a = cos;
        double b = sin;
        double c = -sin;
        double d = cos;
        double e = 0.0;
        double f = 0.0;

        // Open the PDF and modify the first page's content stream
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Push graphics state
            page.Contents.Add(new GSave());

            // Apply rotation via ConcatenateMatrix
            page.Contents.Add(new ConcatenateMatrix(a, b, c, d, e, f));

            // Restore graphics state
            page.Contents.Add(new GRestore());

            // Save the modified PDF
            doc.Save(outputPath);
        }

        // Record the rotation matrix to JSON
        var matrix = new
        {
            a,
            b,
            c,
            d,
            e,
            f
        };

        string json = JsonSerializer.Serialize(matrix, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonPath, json);

        Console.WriteLine($"PDF saved to '{outputPath}'.");
        Console.WriteLine($"Rotation matrix written to '{jsonPath}'.");
    }
}
