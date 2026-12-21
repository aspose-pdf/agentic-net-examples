// Load encrypted PDF, determine PasswordType, and create a plain-text report listing the type for
// each file.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Folder containing the PDF files to inspect
        const string inputFolder = @"C:\PdfFiles";
        // Path of the plain‑text report to generate
        const string reportPath = @"C:\PdfFiles\PasswordReport.txt";

        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder not found: {inputFolder}");
            return;
        }

        // Collect report lines
        var reportLines = new System.Collections.Generic.List<string>();
        reportLines.Add("File Path\tPassword Type");

        // Process each PDF file in the folder
        foreach (string pdfPath in Directory.GetFiles(inputFolder, "*.pdf"))
        {
            string passwordType;

            try
            {
                // Attempt to open the PDF without a password
                // Document implements IDisposable – wrap in using per lifecycle rule
                using (Document doc = new Document(pdfPath))
                {
                    // If the document opened successfully, check whether it is encrypted
                    // When opened without a password, an encrypted PDF with only an owner password
                    // will still open; IsEncrypted indicates that encryption is present.
                    if (doc.IsEncrypted)
                        passwordType = "OwnerPassword";
                    else
                        passwordType = "NoPassword";
                }
            }
            catch (InvalidPasswordException)
            {
                // Opening without a password failed – a user password is required
                passwordType = "UserPassword";
            }
            catch (Exception ex)
            {
                // Any other error – report as unknown and continue
                passwordType = $"Error ({ex.Message})";
            }

            reportLines.Add($"{pdfPath}\t{passwordType}");
        }

        // Write the report to a plain‑text file
        try
        {
            File.WriteAllLines(reportPath, reportLines);
            Console.WriteLine($"Password report generated at: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write report: {ex.Message}");
        }
    }
}