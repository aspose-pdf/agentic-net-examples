// Convert XML to FDF and Archive the Result
//
// Shows how to use Aspose.Pdf's FormDataConverter to convert an XML file to an FDF file and then
// move the generated FDF into an archive folder.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths configuration
        const string xmlInputPath = "input.xml";   // XML data to be converted
        const string fdfTempPath = "output.fdf";   // Temporary FDF file location
        const string archiveFolder = "Archive";    // Folder where the FDF will be stored

        // Validate input XML existence
        if (!File.Exists(xmlInputPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlInputPath}");
            return;
        }

        // Ensure the archive directory exists
        Directory.CreateDirectory(archiveFolder);

        try
        {
            // Convert the XML file to an FDF file using the static API method
            using (FileStream xmlStream = new FileStream(xmlInputPath, FileMode.Open, FileAccess.Read))
            using (FileStream fdfStream = new FileStream(fdfTempPath, FileMode.Create, FileAccess.Write))
            {
                // ConvertXmlToFdf is a static method – call it on the type, not on an instance
                FormDataConverter.ConvertXmlToFdf(xmlStream, fdfStream);
            }

            // Verify that the FDF file was created
            if (!File.Exists(fdfTempPath))
            {
                Console.Error.WriteLine("Conversion failed: FDF file was not created.");
                return;
            }

            // Build the destination path inside the archive folder
            string archivedFdfPath = Path.Combine(archiveFolder, Path.GetFileName(fdfTempPath));

            // Move the FDF file to the archive folder (overwrites if a file with the same name exists)
            if (File.Exists(archivedFdfPath))
                File.Delete(archivedFdfPath);
            File.Move(fdfTempPath, archivedFdfPath);

            Console.WriteLine($"XML successfully converted to FDF and archived at: {archivedFdfPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion or archiving: {ex.Message}");
        }
    }
}