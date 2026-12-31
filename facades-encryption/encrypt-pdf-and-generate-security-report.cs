// Inspect PDF Encryption and Extract Metadata
//
// Demonstrates how to detect if a PDF is encrypted with Aspose.Pdf, open it using a password, read
// document metadata, and generate a plain‑text security inspection report.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Document, PdfException, EncryptionAlgorithm, PermissionFlags

class Program
{
    static void Main()
    {
        const string inputPdf   = "encrypted.pdf";
        const string userPwd    = "user123";
        const string reportPath = "security_report.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Detect whether the PDF is encrypted.
        //    Aspose.Pdf does not expose a Security property on Document. The
        //    recommended way is to try loading the file without a password and
        //    catch PdfException – this exception is thrown only for encrypted
        //    documents.
        // ---------------------------------------------------------------------
        bool isEncrypted = false;
        try
        {
            using (var _ = new Document(inputPdf))
            {
                // If we reach here the document is NOT encrypted.
                isEncrypted = false;
            }
        }
        catch (PdfException)
        {
            // The file could not be opened because it is encrypted.
            isEncrypted = true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error while checking encryption: {ex.Message}");
            return;
        }

        // ---------------------------------------------------------------------
        // 2. If the PDF is encrypted, open it with the supplied password so we
        //    can read its metadata (title, author, subject, etc.).
        //    Aspose.Pdf does not expose the encryption algorithm or the
        //    permission flags after the document is opened, therefore we report
        //    them as "Unknown" when the information is not available.
        // ---------------------------------------------------------------------
        string encryptionAlgorithm = "Unknown";
        string permissions = "Unknown";
        string title = string.Empty;
        string author = string.Empty;
        string subject = string.Empty;

        if (isEncrypted)
        {
            try
            {
                using (Document doc = new Document(inputPdf, userPwd))
                {
                    // Metadata is always available via the Info property.
                    title   = doc.Info.Title;
                    author  = doc.Info.Author;
                    subject = doc.Info.Subject;

                    // The encryption algorithm and permissions are not exposed
                    // directly in the current Aspose.Pdf API. If a future version
                    // adds these members they can be accessed here, e.g.:
                    // encryptionAlgorithm = doc.Encryptor?.EncryptionAlgorithm.ToString() ?? "Unknown";
                    // permissions = doc.Encryptor?.Permissions.ToString() ?? "Unknown";
                }
            }
            catch (InvalidPasswordException ex)
            {
                Console.Error.WriteLine($"Invalid password: {ex.Message}");
                return;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error while opening encrypted PDF: {ex.Message}");
                return;
            }
        }
        else
        {
            // Document is not encrypted – load it normally to read the metadata.
            try
            {
                using (Document doc = new Document(inputPdf))
                {
                    title   = doc.Info.Title;
                    author  = doc.Info.Author;
                    subject = doc.Info.Subject;
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error while reading PDF metadata: {ex.Message}");
                return;
            }
        }

        // ---------------------------------------------------------------------
        // 3. Build the plain‑text security inspection report.
        // ---------------------------------------------------------------------
        string report = $"Security Inspection Report for '{Path.GetFileName(inputPdf)}'{Environment.NewLine}" +
                        $"------------------------------------------------------------{Environment.NewLine}" +
                        $"Is Encrypted          : {isEncrypted}{Environment.NewLine}" +
                        $"Encryption Algorithm  : {encryptionAlgorithm}{Environment.NewLine}" +
                        $"Permissions           : {permissions}{Environment.NewLine}" +
                        $"Title                 : {title}{Environment.NewLine}" +
                        $"Author                : {author}{Environment.NewLine}" +
                        $"Subject               : {subject}{Environment.NewLine}";

        try
        {
            File.WriteAllText(reportPath, report);
            Console.WriteLine($"Report saved to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write report: {ex.Message}");
        }
    }
}
