using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string newScript = "app.alert('New Init Script');";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and assign a document‑level JavaScript action.
        using (Document doc = new Document(inputPath))
        {
            // The "InitScript" concept maps to the document OpenAction in Aspose.PDF.
            doc.OpenAction = new JavascriptAction(newScript);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
