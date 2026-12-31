// Batch Convert XML Form Data to FDF Files
//
// Shows how to iterate through a directory of XML form data files and convert each one to an FDF
// file using Aspose.Pdf's FormDataConverter.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Folder containing the XML files (relative to the executable directory)
        string inputFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "XmlBatch");

        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder not found: {inputFolder}");
            return;
        }

        // Retrieve all XML files in the folder
        string[] xmlFiles = Directory.GetFiles(inputFolder, "*.xml", SearchOption.TopDirectoryOnly);
        if (xmlFiles.Length == 0)
        {
            Console.WriteLine("No XML files found to convert.");
            return;
        }

        // Process each XML file
        foreach (string xmlPath in xmlFiles)
        {
            try
            {
                // Output FDF file path (same name, .fdf extension)
                string fdfPath = Path.ChangeExtension(xmlPath, ".fdf");

                // Open streams for the source XML and the target FDF
                using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read))
                using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Create, FileAccess.Write))
                {
                    // Convert the XML stream to an FDF stream – the method is static
                    FormDataConverter.ConvertXmlToFdf(xmlStream, fdfStream);
                }

                Console.WriteLine($"Converted: {Path.GetFileName(xmlPath)} → {Path.GetFileName(fdfPath)}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error converting '{xmlPath}': {ex.Message}");
            }
        }
    }
}