// Batch Convert FDF Files to XML
//
// Shows how to iterate through a folder of FDF files, convert each one to XML using Aspose.Pdf's
// FormDataConverter, and save the output with a .xml extension.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Folder containing the FDF files (relative to the executable directory)
        string fdfFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FdfFiles");

        if (!Directory.Exists(fdfFolder))
        {
            Console.Error.WriteLine($"Folder not found: {fdfFolder}");
            return;
        }

        // Retrieve all .fdf files in the folder
        string[] fdfFiles = Directory.GetFiles(fdfFolder, "*.fdf");
        if (fdfFiles.Length == 0)
        {
            Console.WriteLine("No FDF files found in the folder.");
            return;
        }

        // Process each FDF file
        foreach (string fdfPath in fdfFiles)
        {
            try
            {
                // Determine the output XML file path (same name, .xml extension)
                string xmlPath = Path.ChangeExtension(fdfPath, ".xml");

                // Convert using streams; ConvertFdfToXml is a static method, call it via the type name
                using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Open, FileAccess.Read))
                using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
                {
                    FormDataConverter.ConvertFdfToXml(fdfStream, xmlStream);
                }

                Console.WriteLine($"Converted: {Path.GetFileName(fdfPath)} → {Path.GetFileName(xmlPath)}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error converting {Path.GetFileName(fdfPath)}: {ex.Message}");
            }
        }
    }
}
