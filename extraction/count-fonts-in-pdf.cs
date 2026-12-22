// Count the total number of fonts extracted and save the count to a text file called FontCount.txt.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "FontCount.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (var doc = new Document(inputPath))
            {
                // Retrieve all fonts used in the document via FontUtilities
                Font[] fonts = doc.FontUtilities.GetAllFonts();
                int fontCount = fonts?.Length ?? 0;

                // Write the count to a text file
                File.WriteAllText(outputPath, fontCount.ToString());

                Console.WriteLine($"Font count ({fontCount}) saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
