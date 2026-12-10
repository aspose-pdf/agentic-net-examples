// Check if PDF Requires Edit (Owner) Password
//
// Loads a PDF, uses Aspose.Pdf.Facades.PdfFileInfo to detect whether an edit/owner password is
// required, and writes the boolean result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string resultFile = "needsEditPwd.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF file information using Aspose.Pdf.Facades
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf);

        // Determine if an edit (owner) password is required.
        // In newer Aspose.PDF versions the property IsOwnerPasswordSet may be missing.
        // Use reflection to obtain it when available; otherwise assume false.
        bool isOwnerPasswordSet = false;
        PropertyInfo ownerProp = typeof(PdfFileInfo).GetProperty("IsOwnerPasswordSet", BindingFlags.Instance | BindingFlags.Public);
        if (ownerProp != null && ownerProp.PropertyType == typeof(bool))
        {
            isOwnerPasswordSet = (bool)ownerProp.GetValue(pdfInfo);
        }
        // If the property does not exist, the only reliable indicator is the encryption flag.
        // An encrypted PDF without a user password typically means an owner password is set.
        // For the purpose of this task we treat any encrypted PDF as requiring an edit password
        // when the explicit flag is unavailable.
        bool needsEditPassword = pdfInfo.IsEncrypted && (ownerProp != null ? isOwnerPasswordSet : true);

        // Record the result in a text file
        try
        {
            File.WriteAllText(resultFile, needsEditPassword.ToString());
            Console.WriteLine($"Edit password requirement written to '{resultFile}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write result: {ex.Message}");
        }
    }
}
