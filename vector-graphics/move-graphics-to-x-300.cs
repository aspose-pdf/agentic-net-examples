// Move Graphics on PDF Page to X = 300
//
// Loads a PDF, finds transformation matrix operators on page 24, changes the X translation to 300
// while keeping Y unchanged, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // for ConcatenateMatrix operator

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; page 24 is accessed via index 24
            if (doc.Pages.Count < 24)
            {
                Console.Error.WriteLine("The document has fewer than 24 pages.");
                return;
            }

            Page page = doc.Pages[24];

            // Iterate over the content operators by index so we can replace an operator in‑place
            for (int i = 0; i < page.Contents.Count; i++)
            {
                Operator op = page.Contents[i];
                if (op is ConcatenateMatrix cm)
                {
                    // Retrieve matrix components via reflection (some versions hide them)
                    double a = (double)cm.GetType().GetField("a", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(cm);
                    double b = (double)cm.GetType().GetField("b", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(cm);
                    double c = (double)cm.GetType().GetField("c", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(cm);
                    double d = (double)cm.GetType().GetField("d", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(cm);
                    double f = (double)cm.GetType().GetField("f", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(cm);

                    // Create a new matrix with the same a,b,c,d,f values but with X translation set to 300
                    var newCm = new ConcatenateMatrix(a, b, c, d, 300, f);

                    // Replace the old operator with the new one using the indexer (no Delete/Insert needed)
                    page.Contents[i] = newCm;
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics on page 24 moved to X=300. Saved as '{outputPath}'.");
    }
}
