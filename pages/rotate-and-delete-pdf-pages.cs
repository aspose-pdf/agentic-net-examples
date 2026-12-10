// Rotate and Delete PDF Pages
//
// Shows how to rotate a specific page in a PDF, delete another page, and save the modified document
// using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "RotateThenDelete.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Rotate page 5 by 90 degrees clockwise
            if (doc.Pages.Count >= 5)
            {
                doc.Pages[5].Rotate = Rotation.on90; // use Rotation enum
            }

            // Delete page 6 if it exists
            if (doc.Pages.Count >= 6)
            {
                doc.Pages.Delete(6);
            }

            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved rotated and trimmed PDF to '{outputPath}'.");
    }
}
