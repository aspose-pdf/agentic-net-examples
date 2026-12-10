// Translate PDF Pages Using Graphics State
//
// Shows how to apply a translation to each page of a PDF by pushing the graphics state,
// concatenating a translation matrix, and restoring the state, then writes the matrix definition to
// a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "translated.pdf";
        const string jsonPath = "matrix.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Translation values (modify as needed)
        double tx = 50.0;
        double ty = 100.0;

        var matrix = new
        {
            a = 1.0,
            b = 0.0,
            c = 0.0,
            d = 1.0,
            e = tx,
            f = ty
        };

        using (Document doc = new Document(inputPath))
        {
            // Apply GSave, translation, and GRestore to each page
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                page.Contents.Add(new GSave());
                page.Contents.Add(new ConcatenateMatrix(1, 0, 0, 1, tx, ty));
                page.Contents.Add(new GRestore());
            }

            doc.Save(outputPath);
        }

        string json = JsonSerializer.Serialize(matrix, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonPath, json);

        Console.WriteLine($"PDF saved to '{outputPath}'.");
        Console.WriteLine($"Translation matrix JSON saved to '{jsonPath}'.");
    }
}