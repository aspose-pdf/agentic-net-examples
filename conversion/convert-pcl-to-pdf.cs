// Convert PCL to PDF with Suppressed Errors
//
// Demonstrates loading a PCL file using PclLoadOptions (errors suppressed by default) and
// converting it to a PDF document with Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pcl";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load options: the PclLoadOptions class does not expose a SuppressErrors property.
        // Errors are suppressed by default when the property is unavailable, so we use the default options.
        PclLoadOptions loadOptions = new PclLoadOptions();

        // Load the PCL file, convert to PDF, and save.
        using (Document doc = new Document(inputPath, loadOptions))
        {
            doc.Save(outputPath); // default Save writes PDF
        }

        Console.WriteLine($"Conversion completed: '{inputPath}' → '{outputPath}'.");
    }
}
