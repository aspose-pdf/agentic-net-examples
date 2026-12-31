// Convert Multiple FDF Files to XML Using FormDataConverter
//
// Demonstrates how to batch‑convert all FDF files in a folder to XML files with matching names
// using Aspose.Pdf's FormDataConverter static method.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Directory containing the source FDF files
        const string inputDirectory = "FdfFiles";
        // Directory where the resulting XML files will be placed
        const string outputDirectory = "XmlOutput";

        if (!Directory.Exists(inputDirectory))
        {
            Console.Error.WriteLine($"Input directory not found: {inputDirectory}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDirectory);

        // Retrieve all FDF files in the input directory (non‑recursive)
        string[] fdfFiles = Directory.GetFiles(inputDirectory, "*.fdf", SearchOption.TopDirectoryOnly);
        if (fdfFiles.Length == 0)
        {
            Console.WriteLine("No FDF files found to convert.");
            return;
        }

        // No need to instantiate FormDataConverter – ConvertFdfToXml is a static method
        foreach (string fdfPath in fdfFiles)
        {
            // Build the matching XML output path (same filename, .xml extension)
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fdfPath);
            string xmlPath = Path.Combine(outputDirectory, fileNameWithoutExt + ".xml");

            try
            {
                // Convert using streams because ConvertFdfToXml expects Stream arguments
                using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Open, FileAccess.Read))
                using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
                {
                    // Call the static method directly on the type
                    FormDataConverter.ConvertFdfToXml(fdfStream, xmlStream);
                }

                Console.WriteLine($"Converted: '{fdfPath}' → '{xmlPath}'");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error converting '{fdfPath}': {ex.Message}");
            }
        }
    }
}
