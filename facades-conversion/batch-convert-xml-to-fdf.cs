// Batch Convert XML to FDF Using FormDataConverter
//
// Shows how to iterate through a directory of XML files and convert each one to an FDF file with
// the same base name using Aspose.Pdf's FormDataConverter.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Directory containing the source XML files
        const string inputDirectory = "XmlInputs";
        // Directory where the generated FDF files will be placed
        const string outputDirectory = "FdfOutputs";

        // Verify input directory exists
        if (!Directory.Exists(inputDirectory))
        {
            Console.Error.WriteLine($"Input directory not found: {inputDirectory}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDirectory);

        // Process each XML file in the input directory
        foreach (string xmlFilePath in Directory.GetFiles(inputDirectory, "*.xml"))
        {
            // Build the corresponding FDF file path with the same base name
            string baseName = Path.GetFileNameWithoutExtension(xmlFilePath);
            string fdfFilePath = Path.Combine(outputDirectory, baseName + ".fdf");

            try
            {
                // Convert the XML file to FDF using stream overloads
                using (FileStream xmlStream = File.OpenRead(xmlFilePath))
                using (FileStream fdfStream = File.Create(fdfFilePath))
                {
                    // ConvertXmlToFdf is a static method; call it via the type name
                    FormDataConverter.ConvertXmlToFdf(xmlStream, fdfStream);
                }
                Console.WriteLine($"Converted: {xmlFilePath} -> {fdfFilePath}");
            }
            catch (Exception ex)
            {
                // Report any conversion errors but continue processing remaining files
                Console.Error.WriteLine($"Error converting '{xmlFilePath}': {ex.Message}");
            }
        }
    }
}
