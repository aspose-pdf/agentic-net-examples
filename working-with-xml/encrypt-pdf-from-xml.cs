// Encrypt PDF from XML with Password Protection
//
// Demonstrates loading XML data into a PDF using Aspose.Pdf, applying password protection and
// specific permissions, and saving the protected document.
//
// Aspose.PDF for .NET 26.11.0 example (Working with XML), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string xmlPath = "data.xml";
        const string pdfPath = "protected.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        try
        {
            // Load XML and generate PDF
            using (Document doc = new Document(xmlPath, new XmlLoadOptions()))
            {
                // Define permissions and apply password protection
                Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;
                doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

                // Save the protected PDF
                doc.Save(pdfPath);
            }

            Console.WriteLine($"Protected PDF saved to '{pdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}