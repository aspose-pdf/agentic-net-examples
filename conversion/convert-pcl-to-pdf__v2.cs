// Convert PCL File to PDF
//
// Demonstrates loading a PCL file with default PclLoadOptions (without suppressing errors) and
// saving it as a PDF using Aspose.Pdf.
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

        // Load the PCL file with default options (SuppressErrors is false by default)
        PclLoadOptions loadOptions = new PclLoadOptions();

        using (Document doc = new Document(inputPath, loadOptions))
        {
            // Save the loaded document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PCL file successfully converted to PDF: {outputPath}");
    }
}